using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosMantenimiento;
using System.Data;
using CapaDatosObjetos;
using Neodynamic.SDK.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Net;
using CapaDeDatos;
using System.Diagnostics;
using CapaDeDatosCaja;
using System.Globalization;
using CapaDeValidacion;

public partial class Mantenimiento_SolicitudPensionJubilacion : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string Error, PVError;
    const string CODIGO_OPCION = "B36_SOLI_PENSION_JUB";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarInsituciones();
            lblCodInstitucion.Text = "NEW";
            lblSoloImprime.Text    = "N";

        }
    }

    void CargarDatos()
    {
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtCodigoSocio.Text);
        txtCodigoSocio.Text = L[0].ToString();

        CargarSolicitudes();
        CargarCuentas();
    }


    void CargarInsituciones()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsMantenimiento(objGen)).CargarInsitutciones(out Error, out PVError);
            if (Error.Length == 0)
            {
                if (PVError.Length == 0)
                {
                    grdServicios.DataSource = dt.Tables[0];
                    grdServicios.DataBind();
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR LISTADO SERVICIO", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR LISTADO SERVICIOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTADO SERVICIO", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTADO SERVICIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR LISTADO SERVICIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR LISTADO SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarSolicitudes()
    {
        try
        {

            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsMantenimiento(objGen)).CargarSolitudes(txtCodigoSocio.Text, out Error, out PVError);

            if (dt.Tables[0].Rows.Count != 0)
            {
                if (Error.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        txtNombreSocio.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
                        grdServiciosContratados.DataSource = dt.Tables[0];
                        grdServiciosContratados.DataBind();

                        Panel1.Visible = true;
                    }
                    else
                    {
                    
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR SOLICITUDES", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR SOLICITUDES");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                else
                {
                 
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SOLICITUDES", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SOLICITUDES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select nombres_socio from v_datos_socios WHERE codigo_socio = " + txtCodigoSocio.Text, out sError));
                txtNombreSocio.Text = d1.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
            }
			
		}
        catch (Exception ex)
        {
            txtNombreSocio.Text = null;
            Panel1.Visible = false;
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SERVICIOS CONTRATADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SERVICIOS CONTRATADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarCuentas()
    {
        string sNombre, sID, sPVError;
        DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                                        txtCodigoSocio.Text, out sNombre, out sID, out sPVError, out sError);

        ddlCtasSocios.DataTextField   = "CUEN_NUMERO_CUENTA";
        ddlCtasSocios.DataValueField  = "CUEN_NUMERO_CUENTA";
        ddlCtasSocios.DataSource      = dt.Tables[0];
        ddlCtasSocios.DataBind();

    }
    void GrabarEliminarInstituciones()
    {
        try
        {
            string Mensajes, sError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];
            if (lblCodInstitucion.Text == "NEW")
            {
                lblCodInstitucion.Text = "0";
            }

            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarInstiJubilacion(lblAccion.Text, lblCodInstitucion.Text, txtNombreInstitucion.Text, txtCargoPersona.Text, txtRucInstitucion.Text, TextPersonaAcargo.Text, out Mensajes, out PVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        lblCodInstitucion.Text = "NEW";
                        OKMessageBox1.ShowMessage(Mensajes);
                        btnNuevo_Click(null,null);
                        CargarInsituciones();
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR INSTITUCIONES", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR INSTITUCIONES");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR INSTITUCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR INSTITUCIONES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INSTITUCIONES JUBILACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INSTITUCIONES JUBILACION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INSTITUCIONES JUBILACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INSTITUCIONES JUBILACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        Button1_Click(null, null);
    }
    protected void grdServicios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdServicios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodInstitucion.Text = ((Label)grdServicios.SelectedRow.FindControl("lblCodigoInstGRD")).Text;
            txtNombreInstitucion.Text = ((Label)grdServicios.SelectedRow.FindControl("lblInstDescripGRD")).Text;
            txtCargoPersona.Text = ((Label)grdServicios.SelectedRow.FindControl("lblInstCargoGRD")).Text;
            TextPersonaAcargo.Text = ((Label)grdServicios.SelectedRow.FindControl("lblPersonCargoGRD")).Text;
            txtRucInstitucion.Text = ((Label)grdServicios.SelectedRow.FindControl("lblInstRucGRD")).Text;

            btnGrabar.Enabled = true;
            btnEliminarSer.Enabled = false;

            //txtNombreInstitucion.Text = null;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtNombreInstitucion.Text = null;
        txtRucInstitucion.Text = null;
        TextPersonaAcargo.Text = null;
        txtCargoPersona.Text = null;
        lblCodInstitucion.Text = "NEW";
    }
    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        lblAccion.Text = null;
		//if (lblCodInstitucion.Text == "NEW")
		//{
			if (txtNombreInstitucion.Text.Length != 0 && txtCargoPersona.Text.Length != 0)
			{
				lblAccion.Text = "GRABAR";
				GrabarEliminarInstituciones();
			}
			else
			{
				OKMessageBox1.ShowMessage("Los Datos no estan Completos...");
			}
		//}

	}
	void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblAccion.Text = null;
        if (txtNombreInstitucion.Text.Length != 0 && txtCargoPersona.Text.Length != 0)
        {
            lblAccion.Text = "ELIMINAR";
            GrabarEliminarInstituciones();
            btnEliminarSer.Enabled = false;
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...");
        }
    }
    protected void btnEliminarSer_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar el Servicio...");
    }
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        lblAccionDet.Text = null;
    }
    protected void btnEliminarSerDet_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Esta Seguro de Eliminar el Detalle...");
    }
    protected void cmdImpContrato_Click(object sender, EventArgs e)
    {
        try
        {
            
            string sMensajeError = "";
            string sPV_Error="";
            r2d2 r = new r2d2();
            DataSet dsCtaActiva = null;

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SolicitudPensionJub_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt, dtn;


            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            /*DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT (select canton from v_lugares " +
                                                                              "where codigo_pais||codigo_provincia||codigo_ciudad||codigo_parroquia = " +
                                                                              "ag.codigo_pais||ag.codigo_provincia||ag.codigo_ciudad||ag.codigo_parroquia) as ciudad " +
                                                                      "FROM  VIMACOOP.sifv_agencias ag " +
                                                                      "WHERE ag.codigo_agencia = " + objUse.SCodSuc, out sError));*/
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

            string sDia = Convert.ToDateTime(System.DateTime.Now.ToString()).Day.ToString();
			string sMes = Convert.ToDateTime(System.DateTime.Now.ToString()).ToString("MMMM", CultureInfo.CreateSpecificCulture("es-MX"));
			string sAnio = Convert.ToDateTime(System.DateTime.Now.ToString()).Year.ToString();

            DataSet dtipc = ((new clsInformacion(objGen)).CargarDatosSql("select tipo_firm_codigo, cuen_numero_cuenta, "
                                                                        + "(select tipo_firm_descripcion from cred_tipos_firmantes "
                                                                        + "where tipo_firm_codigo=cs.tipo_firm_codigo) as tipo_cuenta, "
                                                                        + "(select descripcion from conf_productos p where codigo_producto=cs.codigo_producto "
                                                                        + "and p.codigo_act_financiera=cs.codigo_act_financiera) producto "
                                                                        + "from capta_cuentas_socios cs "
                                                                        + "where cs.codigo_socio=" + txtCodigoSocio.Text
                                                                        + " and codigo_producto in (1,9,10,12) and rownum=1", out sError));

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .2f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla



            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select  email, mcli_numero_id, codigo_usuario from socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select  vs.email, vs.mcli_numero_id, vs.codigo_usuario from v_datos_socios vs where codigo_socio = " + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                lblCedulaSocio.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                lblemailSocio.Text = dt1.Tables[0].Rows[0]["EMAIL"].ToString();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

			try
			{
				dsCtaActiva = ((new clsCaja(objGen)).CertificadoCuentaActiva(txtCodigoSocio.Text, out sPV_Error, out sError));
			}
			catch (Exception ex)
			{
				
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CUENTA ACTIVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CUENTA ACTIVA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


			string sFechaActual = System.DateTime.Now.ToString();

            PdfPCell celd = new PdfPCell(new Phrase(sCiudad + " : " + sDia + " de " + sMes + " de " + sAnio + "\n\n\n\n", letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd.Colspan = 3;
            tsolIng.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("\n\n\nDirigido a: \n\n", letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1.Colspan = 3;
            tsolIng.AddCell(celd1);

            PdfPCell celd3 = new PdfPCell(new Phrase("Nombre : ", letraTabla));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase(" " + TextPersonaAcargo.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd4.Colspan = 2;
            tsolIng.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Cargo : ", letraTabla));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase(" "+ txtCargoPersona.Text, letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd6.Colspan = 2;
            tsolIng.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("Empresa donde Labora : ", letraTabla));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase(" " + txtNombreInstitucion.Text+"\n\n\n\n", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd8.Colspan = 2;
            tsolIng.AddCell(celd8);

            PdfPCell celd8a = new PdfPCell(new Phrase("Presente \n\n\n"
            + "De mis consideraciones\n\n\n\n", letravalor));
            celd8a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd8a.Colspan = 3;
            tsolIng.AddCell(celd8a);

            PdfPCell celd9 = new PdfPCell(new Phrase("Por medio  de la presente yo : " + txtNombreSocio.Text + " con cédula de identidad No. "  + lblCedulaSocio.Text
            + " en calidad de " + ddlTipoEmpleado.SelectedItem.Text + " solicito a usted mediante su gestión que el pago de mi " + ddlTipoPago.SelectedItem.Text 
            + " " +ddlPeriodicidad.SelectedItem.Text + " se acredite directamente a la cuenta : \n\n\n", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd9.Colspan = 3;
            tsolIng.AddCell(celd9);

            PdfPCell celd9a = new PdfPCell(new Phrase("Institución : "  , letraTabla));
            celd9a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9a.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng.AddCell(celd9a);

            PdfPCell celd10a = new PdfPCell(new Phrase("COAC CREA LTDA.", letravalor));
            celd10a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd10a.Colspan = 2;
            tsolIng.AddCell(celd10a);

            PdfPCell celd11 = new PdfPCell(new Phrase("Tipo de Cuenta : ", letraTabla));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng.AddCell(celd11);

            PdfPCell celd12 = new PdfPCell(new Phrase(" " + dtipc.Tables[0].Rows[0]["producto"].ToString(), letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd12.Colspan = 2;
            tsolIng.AddCell(celd12);

            PdfPCell celd11a = new PdfPCell(new Phrase("Número de Cuenta : ", letraTabla));
            celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11a.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng.AddCell(celd11a);
            
            //if(dsCtaActiva.Tables[0].Rows.Count != 0)
            //{
            PdfPCell celd12a = new PdfPCell(new Phrase(ddlCtasSocios.SelectedItem.Text, letravalor));
            celd12a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd12a.Colspan = 2;
            tsolIng.AddCell(celd12a);
            //}
            //else
            //{
            //    PdfPCell celd12a = new PdfPCell(new Phrase("  ", letravalor));
            //    celd12a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //    celd12a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            //    celd12a.Colspan = 2;
            //    tsolIng.AddCell(celd12a);
            //}
            PdfPCell celd13 = new PdfPCell(new Phrase("\n\nAdjunto certificado de cuenta activa.\n\n", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd13.Colspan = 3;
            tsolIng.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase("Sin otro particular suscribo.\n\n\n\n", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd14.Colspan = 3;
            tsolIng.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("\n\n\nAtentamente\n\n\n\n\n"
            +"____________________________________________\n\n"
            + "Nombre : " + txtNombreSocio.Text +"\n\n"
            + "CI: " + lblCedulaSocio.Text+ "\n\n", letravalor));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_CENTER;
            celd15.Colspan = 3;
            tsolIng.AddCell(celd15);
            
            Doc.Add(tsolIng);

            
            #region Formato Certificado cuenta activa +

            Doc.NewPage();

            string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;
            

            string sCadenaPerNaJu = "";

            if ( (lblCedulaSocio.Text).Trim().Length == 10)
            {
                sCadenaPerNaJu = "Que el(la) Sr(ra). " + txtNombreSocio.Text + " portador(a) de la cédula de identidad ";
            }
            else
            {
                sCadenaPerNaJu = "Que " + txtNombreSocio.Text + " con RUC ";
            }

            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letraTitulo = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 90;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .4f, .2f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPCell celdca = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celdca.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdca.HorizontalAlignment = Element.ALIGN_CENTER;
            celdca.Colspan = 3;
            tcab.AddCell(celdca);

            PdfPCell celd1ca = new PdfPCell(new Phrase("\n\n\n\n C E R T I F I C O \n\n\n"
            + "\n\n\n\n", letraTitulo));
            celd1ca.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1ca.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1ca.Colspan = 3;
            tcab.AddCell(celd1ca);

            if (dsCtaActiva.Tables[0].Rows.Count != 0)
            {

                PdfPCell celd2ca = new PdfPCell(new Phrase(sCadenaPerNaJu
                + " Nro. " + lblCedulaSocio.Text + ", es socio(a) de esta Cooperativa desde "
                + Convert.ToDateTime(dsCtaActiva.Tables[0].Rows[0]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("dd")
                + " de " + Convert.ToDateTime(dsCtaActiva.Tables[0].Rows[0]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("MMMM")
                + " de " + Convert.ToDateTime(dsCtaActiva.Tables[0].Rows[0]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("yyyy") + ", manteniendo una cuenta de ahorros ACTIVA, "
                + "designada con el Nro. " + dsCtaActiva.Tables[0].Rows[0]["CUENTA_AHORROS"].ToString(), letravalor));
                celd2ca.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2ca.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd2ca.Colspan = 3;
                tcab.AddCell(celd2ca);

            }
            else
            {
                PdfPCell celd2ca = new PdfPCell(new Phrase(sCadenaPerNaJu
                + " Nro. " + lblCedulaSocio.Text + ", es socio(a) de esta Cooperativa desde "
                + " "
                + " de " 
                + " de " + ", manteniendo una cuenta de ahorros ACTIVA, "
                + "designada con el Nro. " , letravalor));
                celd2ca.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2ca.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd2ca.Colspan = 3;
                tcab.AddCell(celd2ca);
            }

            PdfPCell celd3ca = new PdfPCell(new Phrase("\nPD.: Cualquier alteración  en el presente, deja anulado este certificado. El (la) interesado (da) "
            + "puede hacer uso como a bien tuviere, sin responsabilidad, ni garantía de la COAC CREA LTDA., ni para ninguno de sus funcionarios.", letravalor));
            celd3ca.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3ca.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3ca.Colspan = 3;
            tcab.AddCell(celd3ca);

            PdfPCell celd4ca = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd4ca.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4ca.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd4ca.Colspan = 3;

            tcab.AddCell(celd4ca);

            Doc.Add(tcab);


            PdfPCell celd5ca = new PdfPCell(new Phrase("\n\n\n\nAtentamente,\n\n"
            + "COOPERATIVISMO, AHORRO\n" + "PENSANDO EN EL FUTURO\n\n\n\n\n\n", letravalor));
            celd5ca.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5ca.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5ca.Colspan = 3;

            PdfPCell celd6ca = new PdfPCell(new Phrase("___________________________________\n\n"
            + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n", letravalor));
            celd6ca.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6ca.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6ca.Colspan = 3;

            tpag2.AddCell(celd5ca);
            tpag2.AddCell(celd6ca);
            Doc.Add(tpag2);

            PdfPCell celd7ca = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
            celd7ca.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd7ca.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd8ca = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
            celd8ca.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd8ca.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd9ca = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
            celd9ca.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd9ca.HorizontalAlignment = Element.ALIGN_LEFT;

            tpag3.AddCell(celd7ca);
            tpag3.AddCell(celd8ca);
            tpag3.AddCell(celd9ca);
            Doc.Add(tpag3);

			#endregion

			System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                Response.TransmitFile(path);
            }

            if (lblSoloImprime.Text != "S")
            {
                _guardarActualizar("GRABAR", txtCodigoSocio.Text, out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS INGRESADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS INGRESADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    private void UsuarioBloqueo(out string sBloqueo, out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";
        sBloqueo = "";
        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from SOCIOS_CLAVES_WEB where codigo_socio = " + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    sBloqueo = ds.Tables[0].Rows[0]["ESTADO"].ToString();
                else
                    sBloqueo = "U";
            }
            else
            {
                sEtiqueta = "ERROR : VERIFICAR BLOQUEO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : VERIFICAR BLOQUEO";
            sMensajeError = "Ha ocurrido un error al momento de verificar los datos." + "<br>" +
                            "Mensaje de Error: " + ex + sError + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnDesactivarUsuario_Click(object sender, EventArgs e)
    {
        try
        {
            string sError, sBloqueo, sMensajeError, sEtiqueta;

            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BLOQUEAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BLOQUEAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void _guardarActualizar(string sAccion, string sCodigoSocio, out string sMensajeError)
    {
        string sPVError = "" ;
        string sEtiqueta = "";

        sMensajeError = "";
        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarSolictudes(sAccion, lblCodInstitucion.Text, txtCodigoSocio.Text,  "S", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoEmp, ddlPeriodicidad.SelectedValue, 
                                                                        ddlTipoEmpleado.SelectedValue, ddlTipoPago.SelectedValue, out sMensajeError, out sPVError, out sError))
            {
                if (sPVError.Trim().Length != 0)
                {
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sMensajeError = sError;
            }

            cmdImpContrato.Enabled = false;
            CargarSolicitudes();
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception :  GUARDAR INFO. MOD.";
            sMensajeError = "Ha ocurrido un error al momento de guardar la información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

	protected void grdServiciosContratados_SelectedIndexChanged(object sender, EventArgs e)
	{
        try
        {
            grdServiciosContratados.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodInstitucion.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblCodigoInstitucion")).Text;
            txtNombreInstitucion.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblInstitucion")).Text;
            txtCargoPersona.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblCargoInst")).Text;
            TextPersonaAcargo.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblPersonaEncargadaInst")).Text;
            txtRucInstitucion.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblRucInstitucion")).Text;
            ddlPeriodicidad.SelectedValue = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblPeriodicidadInst")).Text;
            ddlTipoEmpleado.SelectedValue = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblTipoEmp")).Text;
            ddlTipoPago.SelectedValue = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblTipPagoInst")).Text;

            btnGrabar.Enabled = false;
            btnEliminarSer.Enabled = false;
            lblSoloImprime.Text = "S";
            //txtNombreInstitucion.Text = null;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
}