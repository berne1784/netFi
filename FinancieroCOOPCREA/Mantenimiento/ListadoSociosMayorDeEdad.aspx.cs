using CapaDatosObjetos;
using System;
using System.Data;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeValidacion;
using CapaDeDatos;
using CapaDeDatosMantenimiento;
using System.Net;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Collections;
using ClosedXML.Excel;
using System.Web;

public partial class ListadoSociosMayorDeEdad : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B49_SOCIOS_MAYOR_MENOR_EDAD";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            lblfiltroSuc.Text = "N";


            string sMensajeError, sEtiqueta;

            rblTpoConsulta_SelectedIndexChanged(null, null);

            sDatosTipoHipoteca(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataTable dtBuscaSuc = null;
            DataSet dsSucursal = null;
            dtBuscaSuc = CrearTablaTemporalSucursal();
            if (((objUsario)Session["usuarios"]).SCodSuc != "0")
			{
				chkTodasSuc.Enabled = false;
                DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal("1", out sError);
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                { 
                    if(dt.Tables[0].Rows[i]["codigo_sucursal"].ToString() == ((objUsario)Session["usuarios"]).SCodSuc)
                    dtBuscaSuc.Rows.Add(dt.Tables[0].Rows[i]["codigo_sucursal"].ToString(), dt.Tables[0].Rows[i]["descripcion"].ToString());
                }
                dsSucursal = new DataSet();
                dsSucursal.Tables.Add(dtBuscaSuc);
                //ddlSucursales.DataSource = dsSucursal.Tables[0];
                //ddlSucursales.DataBind();

                ddlSucursales.DataTextField = "descripcion";
                ddlSucursales.DataValueField = "codigo_sucursal";
                ddlSucursales.DataSource = dsSucursal.Tables[0];
                ddlSucursales.DataBind();
            }
			else
            {
                DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal("1", out sError);
				ddlSucursales.DataTextField = "descripcion";
				ddlSucursales.DataValueField = "codigo_sucursal";
				ddlSucursales.DataSource = dt.Tables[0];
				ddlSucursales.DataBind();
			}
		}
    }
    DataTable CrearTablaTemporalSucursal()
    {
        DataTable dt = new DataTable();
        //Define the Columns
        dt.Columns.Add(new DataColumn("codigo_sucursal", typeof(string)));
        dt.Columns.Add(new DataColumn("descripcion", typeof(string)));
        return dt;
    }

    public void sDatosTipoHipoteca(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        //try
        //{
        //    DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTablasComunes("11", out sError);
        //    if (sError.Length == 0)
        //    {
        //        ddlEstadoDetalle.DataValueField = "CODIGO_CAMPO1";
        //        ddlEstadoDetalle.DataTextField = "DESCRIPCION_CAMPO";

        //        ddlEstadoDetalle.DataSource = ds.Tables[0];
        //        ddlEstadoDetalle.DataBind();
        //    }
        //    else
        //    {
        //        sEtiqueta = "ERROR : ESTADOS";
        //        sMensajeError = sError;
        //    }
        //}
        //catch (Exception ex)
        //{
        //    sEtiqueta = "Exception: ESTADOS";
        //    sMensajeError = "" + ex + "<br>ERROR : <br>" + sError;
        //}
    }


    void ListaHipotecas()
    {
        string sPV_Error;
        //try
        //{
        //    DataSet dt = (new clsGarantias((objGeneral)Session["servidor"])).ListaHipotecasAutoriza(((objUsario)Session["usuarios"]).SCodigoEmp, rblTpoConsulta.SelectedValue,
        //                                                                                           txtFechaInicial.Text, txtFechaFinal.Text, txtCodSocioIncial.Text, txtCodSocioFinal.Text, txtNumeroCredito.Text,
        //                                                                                           txtApellidos.Text, txtNombres.Text, out sPV_Error, out sError);
        //    if (sError.Length == 0)
        //    {
        //        if (sPV_Error.Length == 0)
        //        {
        //            grdSocMayoMenorEdad.DataSource = dt.Tables[0];
        //            grdSocMayoMenorEdad.DataBind();
        //        }
        //        else
        //        {
        //            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA SOCIOS MAYORES-MENORES EDAD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        //            if (sMensajeErrorAUDI.Length == 0)
        //            {
        //                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA SOCIOS MAYORES-MENORES EDAD");
        //                return;
        //            }
        //            else
        //            {
        //                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
        //                return;
        //            }
        //        }
        //    }
        //    else
        //    {

        //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA SOCIOS MAYORES-MENORES EDAD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        //        if (sMensajeErrorAUDI.Length == 0)
        //        {
        //            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA SOCIOS MAYORES-MENORES EDAD");
        //            return;
        //        }
        //        else
        //        {
        //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
        //            return;
        //        }
        //    }
        //}
        //catch (Exception ex)
        //{
        //    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA SOCIOS MAYORES-MENORES EDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        //    if (sMensajeErrorAUDI.Length == 0)
        //    {
        //        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SOCIOS MAYORES-MENORES EDAD");
        //        return;
        //    }
        //    else
        //    {
        //        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
        //        return;
        //    }
        //}
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdSocMayoMenorEdad.Rows.Count; i++)
        {
            if (((CheckBox)grdSocMayoMenorEdad.Rows[i].FindControl("chkSelecciona")).Checked)
                grdSocMayoMenorEdad.Rows[i].BackColor = System.Drawing.Color.Yellow;
            else
                grdSocMayoMenorEdad.Rows[i].BackColor = System.Drawing.Color.White;
        }
    }

    protected void rblTpoConsulta_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlSucursales.Enabled = false;

        if (rblTpoConsulta.SelectedValue == "F")
        {
            pnlSucursales.Enabled = true;
        }

    }

    protected void btnBuscaSocioInicial_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "BusquedaSociosHipotecas.aspx?codigo=hidCodI&nombre=hidNomI");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('SI')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscaSocioFinal_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "BusquedaSociosHipotecas.aspx?codigo=hidCodF&nombre=hidNomF");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('SF')";
        ModalPopupExtender1.Show();
    }

    protected void grdSocMayoMenorEdad_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        ListaSocioMenorMayor();
    }

	private void ListaSocioMenorMayor()
	{
        if (txtFecInicial.Text.Length == 0)
        {
			OKMessageBox1.ShowMessage("La fecha incial estan incorrecta..");
			return;
		}
		if (txtFecFin.Text.Length == 0)
		{
			OKMessageBox1.ShowMessage("La fecha final esta incorrecta..");
			return;
		}
		ddlEstadoDetalle.SelectedValue ="99";
        string sPV_Error;
		try
		{
			DataSet dt = (new clsMantenimiento((objGeneral)Session["servidor"])).busquedaSocMayMenEdad(ddlEstadoDetalle.SelectedValue,lblfiltroSuc.Text, ddlSucursales.SelectedValue, txtFecInicial.Text, txtFecFin.Text, out sPV_Error, out sError);
			if (sError.Length == 0)
			{
				if (sPV_Error.Length == 0)
				{
                    grdSocMayoMenorEdad.Visible = true;
                    grdSocMayoMenorEdad1.Visible = false;
                    grdSocMayoMenorEdad.DataSource = null;
                    grdSocMayoMenorEdad.DataSource = dt.Tables[0];
                    grdSocMayoMenorEdad.DataBind();
				}
				else
				{
					(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA SOCIOS MAYORES-MENORES EDAD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
					if (sMensajeErrorAUDI.Length == 0)
					{
						OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA SOCIOS MAYORES-MENORES EDAD");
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

				(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA SOCIOS MAYORES-MENORES EDAD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
				if (sMensajeErrorAUDI.Length == 0)
				{
					OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA SOCIOS MAYORES-MENORES EDAD");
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
			(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA SOCIOS MAYORES-MENORES EDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
			if (sMensajeErrorAUDI.Length == 0)
			{
				OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SOCIOS MAYORES-MENORES EDAD");
				return;
			}
			else
			{
				OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
				return;
			}
		}
	}

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        ListaSocioMenorMayor();
    }

    protected void grdSocMayoMenorEdad_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /*if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).EstadoUbicaDoc("1", ((objUsario)Session["usuarios"]).SCodigoUser, "C", out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRDHIPO");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIP_ESTADO";
                        DropDownList1.DataValueField = "CODIGO_ESTADO";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblCodigoEstadoGRDHIPO")).Text;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR ESTADOS GRID");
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar los estados en el Grid." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Numero Linea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName + "<br>", "Exception :  CARGAR ESTADOS GRID");
            }
        }*/
    }




    protected void ddlEstadoDetalle_SelectedIndexChanged(object sender, EventArgs e)
	{
        string sPV_Error;
        DataSet dt = null;

        try
        {
            dt = (new clsMantenimiento((objGeneral)Session["servidor"])).busquedaSocMayMenEdad(ddlEstadoDetalle.SelectedValue, lblfiltroSuc.Text, ddlSucursales.SelectedValue, txtFecInicial.Text, txtFecFin.Text, out sPV_Error, out sError);
            
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ddlEstadoDetalle.SelectedValue == "1")
                    {
						grdSocMayoMenorEdad.Visible = true;
						grdSocMayoMenorEdad1.Visible = false;
                        grdSocMayoMenorEdad.DataSource = null;
                        grdSocMayoMenorEdad.DataSource = dt.Tables[0];
                        grdSocMayoMenorEdad.DataBind();
                        
                    }
                    else
                    {
						grdSocMayoMenorEdad.Visible = false;
						grdSocMayoMenorEdad1.Visible = true;
                        grdSocMayoMenorEdad1.DataSource = null;
                        grdSocMayoMenorEdad1.DataSource = dt.Tables[0];
                        grdSocMayoMenorEdad1.DataBind();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA SOCIOS MAYORES-MENORES EDAD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA SOCIOS MAYORES-MENORES EDAD");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA SOCIOS MAYORES-MENORES EDAD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA SOCIOS MAYORES-MENORES EDAD");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA SOCIOS MAYORES-MENORES EDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SOCIOS MAYORES-MENORES EDAD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }



	protected void chkTodasSuc_CheckedChanged(object sender, EventArgs e)
	{
        if (chkTodasSuc.Checked == true)
        {
            ddlSucursales.Enabled = false;
            lblfiltroSuc.Text = "S";
        }
        else
        {
            ddlSucursales.Enabled = true;
            lblfiltroSuc.Text = "N";
        }
	}
    r2d2 r = new r2d2();
    protected void btnPDF_Click(object sender, EventArgs e)
	{
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabMenMayEdadDPF_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(7);
            tCabCal.WidthPercentage = 80;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(7);
            tDetCal.WidthPercentage = 80;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;


            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("LISTA DE SOCIO MENORES DE EDAD\n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;
            tcab.AddCell(celd5);
            Doc.Add(tcab);

            if (ddlEstadoDetalle.SelectedValue == "1" || ddlEstadoDetalle.SelectedValue == "99")
            {
                PdfPCell celd6 = new PdfPCell(new Phrase("Sucursal", letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("Nombre", letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("Fec.Nacimiento", letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Tiempo(días) Mayor Edad", letravalor));
                celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd9);

                PdfPCell celd11 = new PdfPCell(new Phrase("# Cta.", letravalor));
                celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase("# Celular", letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("Email", letravalor));
                celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd13);
            }
            else
            {
                PdfPCell celd6 = new PdfPCell(new Phrase("Sucursal", letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("Nombre", letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("Fec.Nacimiento", letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Tiempo(días) Mayor Edad", letravalor));
                celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd9);

                PdfPCell celd11 = new PdfPCell(new Phrase("# Cta.", letravalor));
                celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase("Fec.Actualiza", letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("Usu.Actualiza", letravalor));
                celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celd13);

            }

            Doc.Add(tCabCal);

            if (ddlEstadoDetalle.SelectedValue == "1" || ddlEstadoDetalle.SelectedValue == "99")
            {
                for (int i = 0; i < grdSocMayoMenorEdad.Rows.Count; i++)
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad.Rows[i].FindControl("lblNomSucGrdMyMnEdad")).Text, letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCal.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad.Rows[i].FindControl("lblNombMenorGrdMyMnEdad")).Text, letravalor));
                    celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd17.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCal.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad.Rows[i].FindControl("lblFechaNacGrdMyMnEdad")).Text, letravalor));
                    celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd18);

                    PdfPCell celd19 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad.Rows[i].FindControl("lblNumDias18GrdMyMnEdad")).Text, letravalor));
                    celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd19);

                    PdfPCell celd21 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad.Rows[i].FindControl("lblNumCtaGrdMyMnEdad")).Text, letravalor));
                    celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd21);

                    PdfPCell celd22 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad.Rows[i].FindControl("lblNumCellGrdMyMnEdad")).Text, letravalor));
                    celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd22);

                    PdfPCell celd23 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad.Rows[i].FindControl("lblEmailGrdMyMnEdad")).Text, letravalor));
                    celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd23);
                }
            }
            else
            {
                for (int i = 0; i < grdSocMayoMenorEdad1.Rows.Count; i++)
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad1.Rows[i].FindControl("lblNomSucGrdMyMnEdad1")).Text, letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCal.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad1.Rows[i].FindControl("lblNombMenorGrdMyMnEdad1")).Text, letravalor));
                    celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd17.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCal.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad1.Rows[i].FindControl("lblFechaNacGrdMyMnEdad1")).Text, letravalor));
                    celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd18);

                    PdfPCell celd19 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad1.Rows[i].FindControl("lblNumDias18GrdMyMnEdad1")).Text, letravalor));
                    celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd19);

                    PdfPCell celd21 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad1.Rows[i].FindControl("lblNumCtaGrdMyMnEdad1")).Text, letravalor));
                    celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd21);

                    PdfPCell celd22 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad1.Rows[i].FindControl("lblFecActGrdMyMnEdad1")).Text, letravalor));
                    celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd22);

                    PdfPCell celd23 = new PdfPCell(new Phrase(((Label)grdSocMayoMenorEdad1.Rows[i].FindControl("lblUsuActGrdMyMnEdad1")).Text, letravalor));
                    celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetCal.AddCell(celd23);
                }

            }
            Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;
            tpie.AddCell(celd36);

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n  ", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;
            tpie.AddCell(celd37);

            Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************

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
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

	protected void btnExcel_Click(object sender, EventArgs e)
	{
        try
        {
            //lblRowsGRDCRED.Text = "0";
            string sPV_Error = "";
            DataSet ds = null;
            string sFile = "", sMensajeError;
            string ruta = @"C:\REPORTE_MENOR_MAYOR_EDAD";

            try
            {
                ds = (new clsMantenimiento((objGeneral)Session["servidor"])).busquedaSocMayMenEdad(ddlEstadoDetalle.SelectedValue, lblfiltroSuc.Text, ddlSucursales.SelectedValue, txtFecInicial.Text, txtFecFin.Text, out sPV_Error, out sError);
                
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EXPORTAR EXCEL DATOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EXPORTAR EXCEL DATOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : EXPORTAR EXCEL DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : EXPORTAR EXCEL DATOS");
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
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXPORTAR EXCEL DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXPORTAR EXCEL DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existen registros para Exportar a Excel....");
                return;
            }

            ds.Tables[0].Columns.Remove("CODIGO_SOCIO");
            ds.Tables[0].Columns.Remove("CODIGO_SUCURSAL");
            ds.Tables[0].Columns.Remove("EDAD_SOCIO");
            ds.Tables[0].Columns.Remove("HABILITADO");

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("SOCIOS MENORES MAYORES EDAD");

            int aux1 = 1;

            worksheet.Cell("D" + aux1).SetValue("SOCIOS MENORES MAYORES EDAD: ").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("D" + aux1, "Q" + aux1).Merge();
            aux1++;

            //*******************INSERTA EL ENCABEZADO***********************************
            string ColumnWidth;
            int CW = 0;
            int cab = 0;
            int Columnas1 = ds.Tables[0].Columns.Count;
            for (int k = 0; k < ds.Tables[0].Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = RetornaColumnName(CW);
                var Columnas = worksheet.Column(ColumnWidth).Width = ds.Tables[0].Columns[k].ToString().Length + 5;

                worksheet.Cell(aux1, 1 + k).SetValue(ds.Tables[0].Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                cab++;
            }

            worksheet.Cell("A" + (aux1 + 1)).Value = ds.Tables[0].AsEnumerable();

            workbook.SaveAs(@"" + ruta + "\\Reporte.xlsx");
            sFile = @"" + ruta + "\\Reporte.xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Reporte.xlsx", false);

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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXPORTAR EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXPORTAR EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private string RetornaColumnName(int columnNumber)
    {
        int dividend = columnNumber;
        string columnName = String.Empty;
        int modulo;
        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
            dividend = (int)((dividend - modulo) / 26);
        }
        return columnName;

    }
}