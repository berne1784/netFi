
--Despues de crear tablas, ejecutar los privilegios de las siguientes tablas y del paquete de pago agil.
    grant select on coopcrea.serv_productos to mdt_pagoservicios;
    grant select on coopcrea.sifv_ciudades to mdt_pagoservicios;
    grant select on COOPCREA.CAPTA_TRANSACCIONES_OT to mdt_pagoservicios;
    grant select on COOPCREA.CAPTA_TRANSACCIONES_TN to mdt_pagoservicios;
    grant select on COOPCREA.CAPTA_TRANSA_DATOS_ADIC_OT to mdt_pagoservicios;
    grant select on COOPCREA.CAPTA_TRANSA_DATOS_ADIC to mdt_pagoservicios;

alter table MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION modify OBSERVACIONES_ANULA VARCHAR2(2000);
	
insert into mdt_pagoservicios.categorias_servicios_pagos values(12,'Transito',0,'Transito','Servicios para pago agil - ANT, ATM CTE','./assets/icons/pagos/Grupos/PAGOVEHICULAR.svg','/tabs/pagos/pagos-detalle','pagovehicular', 'iconofavorito','Transito',12,'Número de planilla',null, 'A');
insert into mdt_pagoservicios.categorias_servicios_pagos values(13,'TV Pagada',0,'TV Pagada','Servicios para pago agil - CNT, DIRECTV, TVCABLE, RECARGAS','./assets/icons/pagos/Grupos/PAGOVEHICULAR.svg','/tabs/pagos/pagos-detalle','pagovehicular', 'iconofavorito','TV Pagada',13,'Número de planilla',null, 'A');

insert into mdt_pagoservicios.lista_servicios_pagos values (124,'CLARO',1,NULL,10,1,NULL,'a',1,1,'a',null,null,'CLARO',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (125,'MOVISTAR',1,NULL,10,1,NULL,'a',1,1,'a',null,null,'MOVISTAR',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (126,'TUENTI',1,NULL,10,1,NULL,'a',1,1,'a',null,null,'TUENTI',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (127,'ANT',1,NULL,12,1,NULL,'a',1,1,'a',null,null,'ANT',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (128,'ATM',1,NULL,12,1,NULL,'a',1,1,'a',null,null,'ATM',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (129,'CTE',1,NULL,12,1,NULL,'a',1,1,'a',null,null,'ANT',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (130,'Creditos hipotecarios',1,NULL,5,1,NULL,'a',1,1,'a',null,null,'Creditos hipotecarios',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (131,'Planillas',1,NULL,5,1,NULL,'a',1,1,'a',null,null,'Planillas',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (132,'Todos-Obligaciones Patronales',1,NULL,5,1,NULL,'a',1,1,'a',null,null,'Todos-Obligaciones Patronales',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (133,'CEP',1,NULL,6,1,NULL,'a',1,1,'a',null,null,'Pago agil mantiene la prerealizada',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (134,'Ajustes SRI',1,NULL,6,1,NULL,'a',1,1,'a',null,null,'Ajustes SRI',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (135,'Matriculacion',1,NULL,6,1,NULL,'a',1,1,'a',null,null,'Matriculacion',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (136,'Transferencia de Dominio',1,NULL,6,1,NULL,'a',1,1,'a',null,null,'Transferencia de Dominio',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (137,'RISE - GLOBAL ',1,NULL,6,1,NULL,'a',1,1,'a',null,null,'RISE - a la fecha',105);
insert into mdt_pagoservicios.lista_servicios_pagos values (138,'RISE - A LA FECHA',1,NULL,6,1,NULL,'a',1,1,'a',null,null,'RISE - Global',105);


insert into mdt_pagoservicios.mdt_servicios_pago_agil values (1,130112,'CEP',1,14,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (2,130112,'Mercados',1,14,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (3,130112,'Mi Lote',1,14,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (4,130112,'Predio',1,14,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (5,130112,'Quito',1,17,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (6,130112,'Ambato',1,22,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (7,130112,'Rumiñahui',1,23,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (8,140301,'Interagua',2,25,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (9,140301,'EPMAPS - Quito',2,26,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (10,140301,'EMAPAA-Ambato',2,86,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (11,140301,'EMAPAD - Duran',2,33,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (12,140301,'AGUAPEN-Samborondon',2,85,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (13,140304,'CNEL',3,82,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (14,140304,'EEASA-Ambato',3,45,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (15,140305,'Telefono',10,124,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (16,140305,'Planes',10,124,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (17,140305,'Recargas',10,124,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (18,140305,'Datos',10,124,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (19,140305,'Planes',10,125,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (20,140305,'Recargas',10,125,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (21,140305,'Telefono',10,106,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (22,140305,'Planes',10,106,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (23,140305,'Recargas',10,106,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (24,140305,'Recargas',10,126,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (25,140305,'EMOT',5,79,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (26,140305,'Citaciones',12,127,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (27,140305,'Duplicado Licencia conducir tipo A',12,127,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (28,140305,'Transito-Solicitud',12,127,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (29,140305,'Citaciones',12,128,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (30,140305,'Renovacion',12,128,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (31,140305,'Tramites',12,128,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (32,140305,'CTE',12,129,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (33,140305,'Planes',13,106,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (34,140305,'Recargas',13,106,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (35,140305,'Planes',13,107,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (36,140305,'Recargas',13,107,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (37,140305,'Planes',13,108,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (38,140305,'Recargas',13,108,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (39,140305,'Recargas',13,111,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (40,140305,'Netlife',11,113,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (41,140305,'PuntoNet',11,114,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (42,140305,'Saitel',11,115,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (43,140305,'Hughesnet',11,119,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (44,140305,'Intercom',11,120,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (45,140305,'Creditos hipotecarios',5,130,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (46,140305,'Planillas',5,131,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (47,140305,'Todos-Obligaciones Patronales',5,132,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (48,140305,'CEP',6,133,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (49,140305,'Ajustes SRI',6,134,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (50,140305,'Matriculación',6,135,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (51,140305,'Transferencia de Dominio',6,136,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (52,140305,'Etafashion',8,12,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (53,140305,'Belcorp',8,35,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (54,140305,'Avon',8,48,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (55,140305,'Leonisa',8,50,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (56,140305,'Omnilife',8,51,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (57,140305,'Yambal',8,52,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (58,140305,'Oriflame',8,53,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (59,140305,'Azzorti',8,54,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (60,140305,'De Prati',8,56,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (61,140305,'Marcimex',7,59,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (62,140305,'Pycca',7,64,1000,0);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (63,140305,'Artefacta',7,65,1000,1);
insert into mdt_pagoservicios.mdt_servicios_pago_agil values (64,140305,'Transferencia de Dominio',5,104,7868,1);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(65, NULL, 'Energia Electrica Quito', NULL, NULL, 8267, 1, 'Energia Eléctrica Quito', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(66, NULL, 'Energia Eléctrica Guayaquil', NULL, NULL, 8245, 1, 'Energia Eléctrica Guayaquil', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(67, NULL, 'Recaudación EPMAS', NULL, NULL, 7820, 1, 'Recaudación EPMAS', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(68, NULL, 'SENAE-SERVICIO NACIONAL DE ADUANA DEL ECUADOR', NULL, NULL, 8622, 1, 'SENAE-SERVICIO NACIONAL DE ADUANA DEL ECUADOR', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(69, NULL, 'UNIVERSIDAD DE LOS ANDES (UNIANDES)', NULL, NULL, 8538, 1, 'UNIVERSIDAD DE LOS ANDES (UNIANDES)', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(70, NULL, 'TUNEL GUAYASAMIN POSTPAGO', NULL, NULL, 8493, 1, 'TUNEL GUAYASAMIN POSTPAGO ', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(71, NULL, 'IESS RECAUDACION EN LINEA', NULL, NULL, 7925, 1, 'IESS RECAUDACION EN LINEA', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(72, NULL, 'INTERAGUA EN LINEA', NULL, NULL, 7859, 1, 'INTERAGUA EN LINEA', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(73, NULL, 'PAGOS OTECEL - SERVIPAGOS', NULL, NULL, 7864, 0, 'OTECEL PREGUNTAR QUE ES', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(74, NULL, 'TUNEL GUAYASAMIN RECARGAS ', NULL, NULL, 8489, 1, 'TUNEL GUAYASAMIN RECARGAS ', 0);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL VALUES(75, NULL, 'Recargas', 9, 125, 7950, 0, 'RECARGAS MOVISTAR', 0);
	
	
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, NIVEL)  values ('RST','RecaudacionesServiciosTercero',null,71,'N1');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_Municipio','Municipio','RST',7101,'RecaudacionServicioTercero/Municipio.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_AguaPotable','Agua Potable','RST',7102,'RecaudacionServicioTercero/AguaPotable.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_EnergiaElectrica','Energia Electrica','RST',7103,'RecaudacionServicioTercero/EnergiaElectrica.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_TelefoniaMovilFija','Telefonia Movil Fija','RST',7104,'RecaudacionServicioTercero/TelefoniaMovilFija.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_PagoVehicular','Pago Vehicular','RST',7105,'RecaudacionServicioTercero/PagoVehicular.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_Transito','Transito','RST',7106,'RecaudacionServicioTercero/Transito.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_PensionesAlimenticias','Pensiones Alimenticias','RST',7107,'RecaudacionServicioTercero/PensionesAlimenticias.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_TvPagada','Tv Pagada','RST',7108,'RecaudacionServicioTercero/TvPagada.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_Internet','Internet','RST',7119,'RecaudacionServicioTercero/Internet.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_Iess','Iess','RST',7110,'RecaudacionServicioTercero/Iess.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_Sri','Sri','RST',7111,'RecaudacionServicioTercero/Sri.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_CatalogoProducto','CatalogoProducto','RST',7112,'RecaudacionServicioTercero/CatalogoProducto.aspx');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_EmpresaPrivada','Empresa Privada','RST',7113,'RecaudacionServicioTercero/EmpresaPrivada.aspx');

insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, NIVEL)  values ('RST_Reversos','Reversos Servicios de Tercero',null,72,'N1');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_ReversosRecaudaciones','Reversos recaudaciones','RST_reversos',7121,'ReversoServicioTercero/reversos_rst.aspx');

insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, NIVEL)  values ('RST_Reimpresion','Reimpresion Comprobantes',null,73,'N1');
insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET)  values ('RST_ReimpresionComprobantes','Reimpresion Comprobantes','RST_Reimpresion',7122,'ReimpresionComprobantes/reimpresionComprobante.aspx');

Insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET, OPCION_JAVA, OPCION_ESCRITORIO, NIVEL) values ('PA','Pago Agil',null,'800',null,null,null,'N1');
Insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET, OPCION_JAVA, OPCION_ESCRITORIO, NIVEL) values ('PA_MENU','Recaudaciones Pago Agil','PA','1','PagoAgil/RecaudacionesPagoAgil.aspx',null,null,null);
Insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET, OPCION_JAVA, OPCION_ESCRITORIO, NIVEL) values ('PA_RECARGAS','Recargas','PA','1','PagoAgil/RecargasPagoAgil.aspx',null,null,null);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD (ID_ENTIDAD, NOMBRE_ENTIDAD, TIPO_PROVEEDOR, REVERSO, IDENTIFICACION, PREFIJO, CONCILIACION, CIERRE_CAJA, HORA_CIERRE, ANULACION_CAJA, CIERRE_CAJA_M, MONTO_TRF) VALUES(105, 'PAGO AGIL', 'P', 1, '1190005646001', 'PGGL', 1, '1', NULL, '1', '1', NULL);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_CUENTAS (COD_CUENTAS, ID_ENTIDAD, CUEN_NUMERO_CUENTA, CTA_CTE_IFI, CTA_CTE_IP, DOCUMENTO_APROBACION_BCE, VALOR_PORC_RUBRO, CTA_CTE_DES) VALUES(5, 105, '3310029', '3700129', '59310016', 'FO-TI-025', 'V', '3310001');

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES(COD_CONFIGURACION, DESCRIPCION, CLASIFICACION, ID_CANAL) values (26,'COMISION CON IVA WEB','COMIVAWEB',4);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES(COD_CONFIGURACION, DESCRIPCION, CLASIFICACION, ID_CANAL) values (27,'COMISION CON IVA APP','COMIVAAPP',5);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES(COD_CONFIGURACION, DESCRIPCION, CLASIFICACION, ID_CANAL) values (28,'REVERSO COMISION CON IVA WEB','REVCOMIVAWEB',4);
INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES(COD_CONFIGURACION, DESCRIPCION, CLASIFICACION, ID_CANAL) values (29,'REVERSO COMISION CON IVA APP','REVCOMIVAAPP',5);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 1, 4, 152, 17, 100);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 1, 3, 126, 22, 101);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 1, 4, 152, 10, 102);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 1, 3, 126, 11, 103);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 1, 4, 152, 1, 104);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 1, 3, 126, 3, 105);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 0, 2, 50, 6, 106);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 0, 1, 48, 8, 107);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 0, 1, 48, 26, 108);
            
INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 0, 2, 50, 27, 109);

INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 0, 1, 48, 27, 110);
            
INSERT INTO MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE (CODIGO_EMPRESA, ID_ENTIDAD, CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO, COD_CONFIGURACION, CODIGO_PCONTABLE)
VALUES(1, 105, 0, 2, 50, 28, 111);

insert into MDT_PAGOSERVICIOS.MDT_SRP_COMISIONES(CODIGO_COMISION, ID_ENTIDAD, ID_CANAL, VALOR_COMISION) values (13,105,2,0.51);
insert into MDT_PAGOSERVICIOS.MDT_SRP_COMISIONES(CODIGO_COMISION, ID_ENTIDAD, ID_CANAL, VALOR_COMISION) values (14,105,4,0.27);
insert into MDT_PAGOSERVICIOS.MDT_SRP_COMISIONES(CODIGO_COMISION, ID_ENTIDAD, ID_CANAL, VALOR_COMISION) values (15,105,5,0.27);


                
insert into mdt_pagoservicios.mdt_productos_entidad values ((select max(id_producto)+1 from mdt_pagoservicios.mdt_productos_entidad), 'PLACA', 'Placa de automovil', 'T',null,'A', 105, 'Placa:','Eje: AAA01234', 'PLC');
insert into mdt_pagoservicios.mdt_productos_entidad values ((select max(id_producto)+1 from mdt_pagoservicios.mdt_productos_entidad), 'IDENTIFICACION', 'Identificación', 'T',null,'A', 105, 'Identificador:','Eje: 0101010101', 'IDT');
insert into mdt_pagoservicios.mdt_productos_entidad values ((select max(id_producto)+1 from mdt_pagoservicios.mdt_productos_entidad), 'CODIGO', 'Codigo', 'T',null,'A', 105, 'Codigo:','Eje: 0101010101', 'CDG');

INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(1, 1, '1:100MB,MinMovIlim,10MinNac,1GBMovPlay,WhatsAGra', 'acmbCMB17', 1, 20, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(2, 3, '3:1GB,MinMoviIli,30MinNac,3GBMovPlay,WhatsAGra', 'acmbCMB9', 1, 20, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(3, 5, '5:2GB,MinMoviIli,100MinNac,10GBMovPlay,WhatAGra', 'acmbCMB11', 1, 20, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(4, 10, '10:4GB,2GBFacEInst,MiMoviIl,100MiTD,10GMPlay30d,WT', 'acmbCMB13', 1, 20, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(5, 7, '7:3GB,1GBFacEInst,MiMoviIl,100MiTD,10GMPlay30d,WT', 'acmbCMB19', 1, 20, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(6, 1, '$1x1d-100MB+SMS y min,ilim Claro+Fb+WhatsA', NULL, 1, 17, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(7, 2, '$2x2d-300MB+SMS y min,ilim Claro+Fb+WhatsA', NULL, 1, 17, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(8, 3, '$3x3d-1GB+SMS y min,ilim todos+Fb+WhatsA', NULL, 1, 17, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(9, 5, '$5x30d-1GB+100 min todos, ilim 5# Claro+Fb+WhatsA', NULL, 1, 17, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(10, 10, '$10x30d-3GB+200 min todos, ilim 5# Claro+Fb+WhatsA', NULL, 1, 17, 'C');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(11, 1, '1', NULL, 1, 23, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(12, 4, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(13, 1, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(14, 2, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(15, 3, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(16, 5, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(17, 6, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(18, 7, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(19, 8, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(20, 9, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(21, 10, '1', NULL, 1, 75, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(22, 2, '1', NULL, 1, 23, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(23, 3, '1', NULL, 1, 23, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(24, 6, '1', NULL, 1, 23, 'R');
INSERT INTO MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (ID_COMBO, VALOR, PAQUETE, CODIGO, ESTADO, ID_SERVICIO_PAGO_AGIL, TIPO_SERVICIO) VALUES(25, 10, '1', NULL, 1, 23, 'R');



insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, NIVEL)  values ('PA','Pago Agil',null,800,'N1'); 
INSERT INTO COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET, OPCION_JAVA, OPCION_ESCRITORIO, NIVEL) VALUES('PA_MENU', 'Recaudaciones Pago Agil', 'PA', '1', 'PagoAgil/RecaudacionesPagoAgil.aspx', NULL, NULL, NULL); 
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('CAJ_FIN', 'PA_MENU', 'S', 1); 
INSERT INTO COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET, OPCION_JAVA, OPCION_ESCRITORIO, NIVEL) VALUES('PA_RECARGAS', 'Recargas y Combos Prepago', 'PA', '1', 'PagoAgil/RecargasPagoAgil.aspx', NULL, NULL, NULL); 
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('CAJ_FIN', 'PA_RECARGAS', 'S', 1);  

commit;

