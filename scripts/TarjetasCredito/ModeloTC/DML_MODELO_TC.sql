

--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 15-NOVIEMBRE-2023
-- Descripcion: Insert para el proceso de solicitud de TC por MODELO
--------------------------------------------------------------------------------------
 
 
INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('A', 'APROBADO', SYSDATE, 1);

INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('D', 'DEVUELTO', SYSDATE, 1);

INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('E', 'ENTREGADO', SYSDATE, 1);

INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('N', 'NEGADO', SYSDATE, 1);

INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('P', 'PENDIENTE', SYSDATE, 1);

INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('R', 'REVISION TECNICA', SYSDATE, 1);

INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('NM', 'NEGADA POR MODELO', SYSDATE, 1);

INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('ND', 'NO DESEA', SYSDATE, 1);

INSERT INTO COOPCREA.TC_Estado
(Tces_ESTADO, Tces_DESCRIPCION, Tces_FECHACREACION, Tces_ACTIVO)
VALUES('G', 'POR GESTIONAR', SYSDATE, 1);


	
INSERT INTO COOPCREA.SIFV_OPCIONES_DEL_SISTEMA
(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET, OPCION_JAVA, OPCION_ESCRITORIO, NIVEL)
VALUES('TAR_CRED_APROBACION_MODELO', 'Aprobación Negacion de Tarjetas Modelo', '10', '562', 'TarjetasCredito/TCListadoParaAproModelo.aspx', NULL, NULL, NULL);


INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL
(CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('ANL_SER_EL', 'TAR_CRED_APROBACION_MODELO', 'S', 1);

INSERT INTO COOPCREA.CONF_PLANTILLAS_ENVIO_CORREOS
(CODIGO_MAIL, DESCRIPCION_MAIL, CORREO_ENVIA, ASUNTO, TITULO, CUERPO, SERVIDOR_CORREO_SALIENTE, PUERTO, PAGINA_WEB, EMAIL_CONTACTENOS, IMAGEN_ENCABEZADO_EMPRESA, CONTRASENA, IMAGEN_PIE)
VALUES(16, 'SEGURO_DESGRAVAMEN', 'creavirtual@crea.fin.ec', 'INSTRUCTIVO SEGURO DE DESGRAVAMEN TARJETA DE CRÉDITO', NULL, '<!DOCTYPE html>
<html lang=''en''>

<head>
	<meta charset=''UTF-8''>
	<meta http-equiv=''X-UA-Compatible'' content=''IE=edge''>
	<meta name=''viewport'' content=''width=device-width, initial-scale=1.0''>
	<style>
		@import url(''https://fonts.googleapis.com/css2?family=Montserrat:wght@400;600&display=swap'');

		* {
			margin: 0;
			padding: 0;
			-webkit-box-sizing: border-box;
			box-sizing: border-box;
			font-family: ''Montserrat'', sans-serif
		}

		img {
			max-width: 100%;
			display: block
		}

		p {
			font-size: 14px
		}

		.mail-container {
			width: 100%;
			padding: 20px
		}

		.mail-container .mail {
			margin: 0 auto;
			width: 100%;
			max-width: 650px;
		}

		.mail-container .mail .content {
			width: 100%;
			display: block;
			margin: 35px 0
		}

		.mail-container .mail .border-mail {
			width: 100%;
			padding: 8px 12px;
			border: 1px solid #0f76bc;
			line-height: 23px;
			font-size: 14px;
			color: #3b3f44
		}

		.mail-container .mail .content .socio {
			display: block;
			margin-bottom: 15px;
			text-align: center;
		}

		.mail-container .mail .content .title {
			display: block;
			text-align: center;
			color: #FFF;
			width: 100%;
			padding: 6px 12px;
			background: #0f76bc;
			font-weight: 600;
			font-size: 15px
		}

		.mail-container .mail .content .text {
			width: 100%;
			padding: 8px 12px;
			/*border: 1px solid #0f76bc;*/
			line-height: 23px;
			font-size: 14px;
			color: #3b3f44;
			text-align: justify;
		}

		.mail-container .mail .footer {
			width: 100%;
			display: -webkit-box;
			display: -ms-flexbox;
			display: flex;
			-ms-flex-wrap: nowrap;
			flex-wrap: nowrap;
			justify-content: center;
		}

		.mail-container .mail .footer img {
			width: 100%;
			display: block
		}

		.mail-container .mail .footer img:first-child {
			width: 75%
		}

		.mail-container .mail .footer img:last-child {
			width: 25%
		}

		.mail-container .mail .info-footer {
			max-width: 100%;
			font-size: 9.5px;
			display: block;
			margin-top: 7px;
			color: #0f76bc;
		}
	</style>
</head>

<body>
	<div class=''mail-container''>
		<div class=''mail''><img src=''https://ws.crea.fin.ec/CDN/header-correo.jpeg''>
			<div class=''border-mail''>
				<div class=''content''>
					<p class=''socio''><b>Estimado(a) socio(a): pv_name</b></p>
					<div class=''text''>pv_cuerpo<br><br> Si. Ud no realiz&oacute; esta solicitud comun&iacute;quese inmediatamente a nuestro 
					Contact Center al 07 500 5500.</div>
					</div>
					<div class=''footer''>
						<img style=''width:75%;'' src=''https://ws.crea.fin.ec/CDN/footer-correo.png'' class=''header''><img style=''width:25%;'' src=''https://ws.crea.fin.ec/CDN/tarjeta-animacion.gif'' class=''header''></div>
						<p class=''info-footer''>Ll&eacutevela a todas partes, pague donde quiera y controle sus consumos
							de inmediato.</p>
					</div>
				</div>
			</div>
</body>

</html>', 'smtp.office365.com', 587, 'www.crea.fin.ec', 'info@crea.fin.ec', NULL, 'Cr3a.2021*+', NULL);


Insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA (CODIGO_OPCION,DESCRIPCION,PERTENECE_A,ORDEN,OPCION_NET,OPCION_JAVA,OPCION_ESCRITORIO,NIVEL) 
values ('TAR_GEST_TC_PREAPROBADA','Gestión TC Preaprobadas','10','563','TarjetasCredito/GestionTCPreAprobada.aspx',null,null,null);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('JEF_AGEN', 'TAR_GEST_TC_PREAPROBADA', 'S', 1);




INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('SUP_OPERA', 'TAR_GEST_TC_PREAPROBADA', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('NAT_FIN', 'TAR_GEST_TC_PREAPROBADA', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('COOR_SE', 'TAR_GEST_TC_PREAPROBADA', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('DIR_SER_EL', 'TAR_GEST_TC_PREAPROBADA', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('OFC_SR', 'TAR_GEST_TC_PREAPROBADA', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('OF_INV', 'TAR_GEST_TC_PREAPROBADA', 'S', 1);