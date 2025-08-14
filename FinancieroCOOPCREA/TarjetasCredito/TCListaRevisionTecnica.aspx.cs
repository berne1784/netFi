using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using System.Data;
using CapaDeValidacion;
using CapaDeDatosTarjetasCredito;
using CapaDeDatos;
using System.Diagnostics;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Net;
using Ionic.Zip;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CRED_LISTA_REVISION_TEC";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
			btnBuscar_Click(null,null);
		}
    }

    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "entregar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string codigoSocio = ((Label)grdDatos.Rows[rowNum].FindControl("lblCodSocioGRD")).Text;
                string numeroSolicitud = ((Label)grdDatos.Rows[rowNum].FindControl("lblCodigoSolicitudGRD")).Text;

                string r = RevisarTarjeta(codigoSocio, numeroSolicitud);

                if (r != null)
                {

					string[] cortarpath = r.Split('\\');

					WebClient client = new WebClient();
					Byte[] buffer = client.DownloadData(r);

					if (buffer != null)
					{
						string base64String = Convert.ToBase64String(buffer, 0, buffer.Length);
						ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:download('" + base64String + "', '" + cortarpath[cortarpath.Length - 1] + "','pdf');</script>", false);

						OKMessageBox1.ShowMessage("Revision con Exito");
						btnBuscar_Click(null, null);
					}
					else
					{
						OKMessageBox1.ShowMessage("Error al leer archivo pdf");
					}
				}

            }
            catch (Exception ex)
            {         

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE SOLICITUD TARJETA CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE SOLICITUD TARJETA CREDITO");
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

    protected string RevisarTarjeta(string codigoSocio,string codigoSolicitud) {
        try
        {
            string sError, sPVError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

			bool r = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).EnviarRevisionTecnicaTarjetaCredito(objUse.SCodigoEmp, codigoSocio, codigoSolicitud, objUse.SCodigoUser, out sPVError, out sError);
			if (!r)
            {
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError);
                    return null;
                }
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError);
                    return null;
                }
            }
			
			return imprimirPDf(codigoSocio, codigoSolicitud);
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento PARA REVISION TECNICAr : REVISION TECNICA TARJETA CREDITO..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : Entregar tarjeta credito");
            return null;
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {

            DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).BuscarTarjetasRevisionTecnica(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                dt.Tables[0].Columns.Add("check", typeof(System.Boolean));
				dt.Tables[0].Columns["check"].Expression = "false";
				ViewState["tarjetas"] = dt.Tables[0];
				grdDatos.DataSource = dt.Tables[0];
                grdDatos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA DE TARJETAS CREDITOS REVISION TECNICA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA PARA REVISION TECNICA TARJETAS CREDITOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA DE TARJETAS CREDITOS PARA REVISION TECNICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA PARA REVISION TECNICA TARJETAS CREDITOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEntregar_Click(object sender, EventArgs e)
    {
		ZipFile zip = new ZipFile();
		r2d2 r = new r2d2();
		string sIP = Request.UserHostAddress;
		string sNombreDocumento = "ActasTarjetaCred_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".zip";
		string sRutaZip = r.pathTemp + @"temp\" + sNombreDocumento;
		string path = null;

		for (int i = 0; i < grdDatos.Rows.Count; i++) {
            if (((CheckBox)grdDatos.Rows[i].FindControl("chkMarcarGRD")).Checked)
            {
                string codigoSocio = ((Label)grdDatos.Rows[i].FindControl("lblCodSocioGRD")).Text;
                string numeroSolicitud = ((Label)grdDatos.Rows[i].FindControl("lblCodigoSolicitudGRD")).Text;

				path = RevisarTarjeta(codigoSocio, numeroSolicitud);
				if (path == null)
				{
					break;
				}
				else {
					zip.AddFile(path, "");
				}
			}
        }
		if (path != null) {
			btnBuscar_Click(null, null);
			zip.Save(sRutaZip);
			//Response.Redirect("~/printxls.aspx?archivo=" + sRutaZip);
			WebClient client = new WebClient();
			Byte[] buffer = client.DownloadData(sRutaZip);
			string[] cortarpath = sRutaZip.Split('\\');

			if (buffer != null)
			{
				string base64String = Convert.ToBase64String(buffer, 0, buffer.Length);
				ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:download('" + base64String + "', '" + cortarpath[cortarpath.Length - 1] + "','zip');</script>", false);

				OKMessageBox1.ShowMessage("Entrega con Exito");
				btnBuscar_Click(null, null);
			}
			else
			{
				OKMessageBox1.ShowMessage("Error al leer archivo zip");
			}
		}
	}


    protected void chkMarcarTodo_CheckedChanged(object sender, EventArgs e)
    {
		DataTable dt = (DataTable) ViewState["tarjetas"];
		if (dt != null)
		{
			dt.Columns["check"].Expression = chkMarcarTodo.Checked?"true":"false";
			grdDatos.DataSource = dt;
			grdDatos.DataBind();
		}
	}

    protected string imprimirPDf(string codigoSocio, string codigoSolicitud) 
	{
		r2d2 r = new r2d2();

		string sNombreDocumento = "";
		string sRutaArchivo = "";
		decimal sValorTitular = 0;
			try
			{
				string sIP = Request.UserHostAddress;
				sNombreDocumento = "ActaTarjetaCred_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + "_" + codigoSolicitud + ".pdf";
				string fic = r.pathTemp + @"temp\" + sNombreDocumento;
			sRutaArchivo = fic;

				decimal sValorPeriodicidadTit = 1;

				objUsario objUse = (objUsario)Session["usuarios"];
				objGeneral objGen = (objGeneral)Session["servidor"];

				StringWriter sw = new StringWriter();
				string html = sw.ToString();

				string pdfpath = Server.MapPath("PDFs");

			//Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
			Document Doc = new Document(PageSize.A4, 15f, 15f, 70f, 180f);
				Doc.AddAuthor("Juan Carlos Barrera");
				Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

				//Doc.SetMargins(45, 40, 30, 18);

				//iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

				//PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));







			//iTextSharp.text.Document Doc = new Document(PageSize.A4, 15f, 15f, 70f, 185f);

			iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

			PdfWriter pdfWriter = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
			pdfWriter.PageEvent = new HeaderFooterActa();
			//Doc.Open();













			Doc.Open();


				//*********************TITULO******************
				try
				{
					Font LetTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, Font.UNDERLINE, BaseColor.BLACK);
					Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLDITALIC, BaseColor.BLACK);
					Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

				Font TipoLetraSubTituloA = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

				PdfPTable tTitCuadro = new PdfPTable(2);
					tTitCuadro.WidthPercentage = 100;
					tTitCuadro.HorizontalAlignment = 0;
					float[] widthsTitCuadro = new float[] { .2f, .5f };
					tTitCuadro.SetWidths(widthsTitCuadro);

					PdfPTable tTit1 = new PdfPTable(2);
					tTit1.WidthPercentage = 100;
					tTit1.TotalWidth = page.Width - 90;
					tTit1.HorizontalAlignment = 0;
					float[] widthsTit1 = new float[] { .2f, .2f };
					tTit1.SetWidths(widthsTit1);

					PdfPCell celdT1 = new PdfPCell(new Phrase("\nACTA TÉCNICA DE CALIFICACIÓN DE TARJETA CRÉDITO", LetTitulo));
					celdT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdT1.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdT1.UseVariableBorders = true;
					celdT1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
					celdT1.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
					celdT1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
					celdT1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
					celdT1.Colspan = 2;
					tTit1.AddCell(celdT1);

					PdfPCell celda1 = new PdfPCell((tTit1));
					celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
					celda1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
					celda1.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
					celda1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
					//tTitCuadro.AddCell(celda1);

					//iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
					//imagen.BorderWidth = 0;
					//imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
					//float percentage = 0.0f;
					//percentage = 100 / imagen.Width;
					//imagen.ScalePercent(percentage * 100);
					//imagen.ScaleAbsolute(150, 70);

					// iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogoCompleto.png");
					

					tTitCuadro.AddCell(celda1);
					//Doc.Add(tTitCuadro);
				}
				catch (Exception ex)
				{
					OKMessageBox1.ShowMessage("" + ex, "Exception : TITULO");
					return null;
				}


				try
				{

					DataSet dsinfTec = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).DatosSolicitudTarjeta("1", codigoSocio, codigoSolicitud, out sError);

					//sValorPeriodicidadTit = Convert.ToDecimal(dsinfTec.Tables[7].Rows[0]["VAL_PERIODICIDAD"].ToString());

					Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
					Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLACK);
					Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
					Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
					Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);
				Font TipoLetraSubTituloA = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
					string sGarante = " "; // dsinfTec.Tables[5].Rows.Count;

					PdfPTable tInfoBasica = new PdfPTable(6);
					tInfoBasica.WidthPercentage = 100;
					tInfoBasica.TotalWidth = page.Width - 100;
					tInfoBasica.HorizontalAlignment = 1;
					float[] widthsInfoBasica = new float[] { .2f, .1f, .1f, .2f, .1f, .1f };
					tInfoBasica.SetWidths(widthsInfoBasica);

				PdfPCell celd2A = new PdfPCell(new Phrase("\n\n ", TipoLetraSubTituloA));

				celd2A.Border = Rectangle.NO_BORDER;
				celd2A.HorizontalAlignment = Element.ALIGN_RIGHT;
				celd2A.Colspan = 6;
				tInfoBasica.AddCell(celd2A);


				//----------------------------------

				PdfPCell celd2 = new PdfPCell(new Phrase("                                                    VINCULADO  ", TipoLetraSubTituloA));

				celd2.Border = Rectangle.NO_BORDER;
				celd2.HorizontalAlignment = Element.ALIGN_CENTER;
					celd2.Colspan = 3;
					tInfoBasica.AddCell(celd2);

					if (dsinfTec.Tables[0].Rows[0]["VINCULADO"].ToString().Trim().Equals("S"))
					{
						PdfPCell celd3 = new PdfPCell(new Phrase("    SI ", letravalor));
						
						celd3.HorizontalAlignment = Element.ALIGN_LEFT;
						celd3.Colspan = 3;
						tInfoBasica.AddCell(celd3);
					}
					else
					{
						PdfPCell celd3 = new PdfPCell(new Phrase("    NO ", letravalor));
				
					celd3.HorizontalAlignment = Element.ALIGN_LEFT;
						celd3.Colspan = 1;
						tInfoBasica.AddCell(celd3);
					}


				PdfPCell celdAux = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
				celdAux.Border = Rectangle.NO_BORDER;
				tInfoBasica.AddCell(celdAux);
				PdfPCell celdAux2 = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
				celdAux2.Border = Rectangle.NO_BORDER;
				tInfoBasica.AddCell(celdAux2);








				PdfPCell celd4 = new PdfPCell(new Phrase("EJECUTIVO: ", TipoLetraSubTitulo));
					celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
				
				    celd4.Border= Rectangle.NO_BORDER;
					celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
					tInfoBasica.AddCell(celd4);

					PdfPCell celd5 = new PdfPCell(new Phrase(dsinfTec.Tables[0].Rows[0]["NOMBRE_USUARIO_EJECUTIVO"].ToString(), letravalor));
					
					celd5.HorizontalAlignment = Element.ALIGN_LEFT;
					celd5.Colspan = 2;
					tInfoBasica.AddCell(celd5);

					PdfPCell celdNC1 = new PdfPCell(new Phrase("FECHA:", TipoLetraSubTitulo));
				celdNC1.Border = Rectangle.NO_BORDER;
					celdNC1.HorizontalAlignment = Element.ALIGN_RIGHT;
					tInfoBasica.AddCell(celdNC1);

					PdfPCell celdNC2 = new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyyy"), letravalor));
	
					celdNC2.HorizontalAlignment = Element.ALIGN_LEFT;
					celdNC2.Colspan = 2;
					tInfoBasica.AddCell(celdNC2);

					//--------------------------------

					PdfPCell celd6 = new PdfPCell(new Phrase("DEUDOR: ", TipoLetraSubTitulo));
				celd6.Border = Rectangle.NO_BORDER;
				celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
					tInfoBasica.AddCell(celd6);

					PdfPCell celd7 = new PdfPCell(new Phrase(dsinfTec.Tables[0].Rows[0]["NOMBRES"].ToString().Trim(), letravalor));
				
					celd7.HorizontalAlignment = Element.ALIGN_LEFT;
					celd7.Colspan = 2;
					tInfoBasica.AddCell(celd7);

					PdfPCell celd6h = new PdfPCell(new Phrase("HORA: ", TipoLetraSubTitulo));
				celd6h.Border = Rectangle.NO_BORDER;
				celd6h.HorizontalAlignment = Element.ALIGN_RIGHT;
					tInfoBasica.AddCell(celd6h);

					PdfPCell celd7h = new PdfPCell(new Phrase(System.DateTime.Now.ToString("hh:mm:ss"), letravalor));
					
					celd7h.HorizontalAlignment = Element.ALIGN_LEFT;
					celd7h.Colspan = 2;
					tInfoBasica.AddCell(celd7h);




				





				PdfPCell celd8 = new PdfPCell(new Phrase("GARANTE: ", TipoLetraSubTitulo));
				celd8.Border = Rectangle.NO_BORDER;
				celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
					tInfoBasica.AddCell(celd8);

					if (dsinfTec.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
					{
						PdfPCell celd9 = new PdfPCell(new Phrase(dsinfTec.Tables[0].Rows[0]["NOMBRES"].ToString().Trim(), letravalor));
						
						celd9.HorizontalAlignment = Element.ALIGN_LEFT;
						celd9.Colspan = 2;
						tInfoBasica.AddCell(celd9);
					}
					else
					{
						PdfPCell celd9 = new PdfPCell(new Phrase(" ", letravalor));
					
						celd9.HorizontalAlignment = Element.ALIGN_LEFT;
						celd9.Colspan = 2;
						tInfoBasica.AddCell(celd9);
					}

					

					PdfPCell celd10 = new PdfPCell(new Phrase("AGENCIA: ", TipoLetraSubTitulo));
				celd10.Border = Rectangle.NO_BORDER;
				celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
					tInfoBasica.AddCell(celd10);

					PdfPCell celd11 = new PdfPCell(new Phrase(objUse.SNomSuc, letravalor));
					
					celd11.HorizontalAlignment = Element.ALIGN_LEFT;
					celd11.Colspan = 2;
					tInfoBasica.AddCell(celd11);





				PdfPCell celdAux16 = new PdfPCell(new Phrase("_________________________________", TipoLetraTitulo));
				celdAux16.Border = Rectangle.NO_BORDER;
				celdAux16.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux16.Colspan = 6;
				tInfoBasica.AddCell(celdAux16);















				Doc.Add(tInfoBasica);

				Doc.Add(Chunk.NEWLINE);


				//tCuadroInfBasic.AddCell(celda1);
				//Doc.Add(tCuadroInfBasic);
			}
				catch (Exception ex)
				{
					OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN BÁSICA");
					Doc.Close();
					return null;
				}
				//*********************FIN INFORMACIÓN BÁSICA********************


				//**********************CONDICIONES DEL TARJETA CREDITO*************************
				try
				{
					string sTieneGarante, sMensajeError, sEtiqueta;
					DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).DatosSolicitudTarjeta("1", codigoSocio, codigoSolicitud, out sError);

					sValorTitular = Convert.ToDecimal(ds.Tables[0].Rows[0]["CUPO_SOLICITADO"].ToString());
					//sCodSectorTit = ""; //ds.Tables[2].Rows[0]["CODIGO_SECTOR_TIT"].ToString();

					Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
					Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLACK);
					Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
					Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
					Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD);
				Font letravalorA = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);
				Font TipoLetraSubTituloA = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
				Font TipoLetraSubTituloZ = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

				PdfPTable tCondiCred = new PdfPTable(6);
					tCondiCred.WidthPercentage = 100;
					tCondiCred.TotalWidth = page.Width - 90;
					tCondiCred.HorizontalAlignment = 0;
					float[] widthsCondiCred = new float[] { .2f, .1f, .1f, .2f, .1f, .1f };
					tCondiCred.SetWidths(widthsCondiCred);

					PdfPTable tCuadroCondicionCred = new PdfPTable(1);
					tCuadroCondicionCred.WidthPercentage = 100;
					tCuadroCondicionCred.HorizontalAlignment = 0;
					float[] widthstCuadroCondicionCred = new float[] { .5f };
					tCuadroCondicionCred.SetWidths(widthstCuadroCondicionCred);

					//--------------------------------

					PdfPCell celd1 = new PdfPCell(new Phrase("CUPO SOLICITADO: ", TipoLetraSubTituloA));
				celd1.Border = Rectangle.NO_BORDER;
				celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
					tCondiCred.AddCell(celd1);

					PdfPCell celd2 = new PdfPCell(new Phrase("$ " + Convert.ToDecimal(ds.Tables[0].Rows[0]["CUPO_SOLICITADO"].ToString()).ToString("##,##0.00"), letravalorA));
					
					celd2.HorizontalAlignment = Element.ALIGN_LEFT;
					celd2.Colspan = 2;
					tCondiCred.AddCell(celd2);

					PdfPCell celd3 = new PdfPCell(new Phrase("TIPO PAGO: ", TipoLetraSubTitulo));
				celd3.Border = Rectangle.NO_BORDER;
				celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
					tCondiCred.AddCell(celd3);

					PdfPCell celd4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString(), letravalorA));
					
					celd4.HorizontalAlignment = Element.ALIGN_LEFT;
					celd4.Colspan = 2;
					tCondiCred.AddCell(celd4);

					PdfPCell celd5 = new PdfPCell(new Phrase("CUPO APROBADO: ", TipoLetraSubTitulo));
				celd5.Border = Rectangle.NO_BORDER;
				celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
					tCondiCred.AddCell(celd5);

					PdfPCell celd6 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(ds.Tables[0].Rows[0]["CUPO_APROBADO"].ToString()).ToString("##,##0.00"), letravalorA));
					
					celd6.HorizontalAlignment = Element.ALIGN_LEFT;
					celd6.Colspan = 2;
					tCondiCred.AddCell(celd6);

					PdfPCell celd10 = new PdfPCell(new Phrase("TIPO DE COBRO: ", TipoLetraSubTitulo));
				celd10.Border = Rectangle.NO_BORDER;
				celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
					tCondiCred.AddCell(celd10);

					PdfPCell celd11 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_COBRO"].ToString(), letravalorA));
			
					celd11.HorizontalAlignment = Element.ALIGN_LEFT;
					celd11.Colspan = 2;
					tCondiCred.AddCell(celd11);

					PdfPCell celd11a = new PdfPCell(new Phrase("BIN: ", TipoLetraSubTitulo));
				celd11a.Border = Rectangle.NO_BORDER;
				celd11a.HorizontalAlignment = Element.ALIGN_RIGHT;
					tCondiCred.AddCell(celd11a);

					PdfPCell celd11b = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["BIN"].ToString(), letravalorA));
		
					celd11b.HorizontalAlignment = Element.ALIGN_LEFT;
					celd11b.Colspan = 2;
					tCondiCred.AddCell(celd11b);

					PdfPCell celbas = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
				celbas.Border = Rectangle.NO_BORDER;
				celbas.HorizontalAlignment = Element.ALIGN_LEFT;
					tCondiCred.AddCell(celbas);

					PdfPCell celbas1 = new PdfPCell(new Phrase(" ", letravalor));
				celbas1.Border = Rectangle.NO_BORDER;
				celbas1.HorizontalAlignment = Element.ALIGN_LEFT;
					celbas1.Colspan = 2;
					tCondiCred.AddCell(celbas1);

					PdfPCell celd13 = new PdfPCell(new Phrase("TIPO DE GARANTÍA: ", TipoLetraSubTitulo));
				celd13.Border = Rectangle.NO_BORDER;
				celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
					tCondiCred.AddCell(celd13);

				//string sDescripcionGar = "";
				//for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
				//{
				//    sDescripcionGar = sDescripcionGar + ds.Tables[1].Rows[i]["tiga_descripcion"].ToString() + "\n";
				//}



				














				PdfPCell celd14 = new PdfPCell(new Phrase(/*sDescripcionGar*/"", letravalor));
					
					celd14.HorizontalAlignment = Element.ALIGN_LEFT;
					celd14.Colspan = 2;
					tCondiCred.AddCell(celd14);

					PdfPCell celbas3 = new PdfPCell(new Phrase("SOLO EN CASO DE APLICAR", TipoLetraSubTitulo));
				celbas3.Border = Rectangle.NO_BORDER;
				celbas3.HorizontalAlignment = Element.ALIGN_LEFT;
					tCondiCred.AddCell(celbas3);

					PdfPCell celbas4 = new PdfPCell(new Phrase(" ", letravalorA));
				celbas4.Border = Rectangle.NO_BORDER;
				celbas4.HorizontalAlignment = Element.ALIGN_LEFT;
					celbas4.Colspan = 2;
					tCondiCred.AddCell(celbas4);







				Font TipoLetraSubTituloD = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

				PdfPCell celCarac0Az = new PdfPCell(new Phrase("_______________________________________________________________________________________________________________", TipoLetraSubTituloD));
				celCarac0Az.Border = Rectangle.NO_BORDER;
				celCarac0Az.HorizontalAlignment = Element.ALIGN_CENTER;
				celCarac0Az.Colspan = 7;
				tCondiCred.AddCell(celCarac0Az);


				PdfPCell celdAux61 = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
				celdAux61.Border = Rectangle.NO_BORDER;
				celdAux61.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux61.Colspan = 6;
				tCondiCred.AddCell(celdAux61);


				PdfPCell celd85 = new PdfPCell(new Phrase("CALIFICACIÓN EQUIFAX:", TipoLetraSubTituloA));
				celd85.BorderColor = new BaseColor(36, 113, 163);
				celd85.Border = Rectangle.NO_BORDER;
				celd85.HorizontalAlignment = Element.ALIGN_CENTER;
				celd85.Colspan = 6;
				tCondiCred.AddCell(celd85);

				PdfPCell celdAux611 = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
				celdAux611.Border = Rectangle.NO_BORDER;
				celdAux611.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux611.Colspan = 6;
				tCondiCred.AddCell(celdAux611);




				PdfPCell celdEqx1 = new PdfPCell(new Phrase("Resultado Evaluación: ", TipoLetraSubTitulo));
				celdEqx1.Border = Rectangle.NO_BORDER;
				celdEqx1.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1.Colspan = 3;
					tCondiCred.AddCell(celdEqx1);

					if (ds.Tables[8].Rows[0]["RESULTADO_EVALUACION"].ToString().Trim().Length > 0)
					{
						PdfPCell celdEqx2 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["RESULTADO_EVALUACION"].ToString(), letravalor));
						
						celdEqx2.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx2.Colspan = 1;
						tCondiCred.AddCell(celdEqx2);

					PdfPCell celdEqx1a = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1a.Border = Rectangle.NO_BORDER;
					celdEqx1a.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1a.Colspan = 2;
					tCondiCred.AddCell(celdEqx1a);

				}
					else
					{
						PdfPCell celdEqx2 = new PdfPCell(new Phrase(" ", letravalor));
						
						celdEqx2.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx2.Colspan = 1;
						tCondiCred.AddCell(celdEqx2);

					PdfPCell celdEqx1a = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1a.Border = Rectangle.NO_BORDER;
					celdEqx1a.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1a.Colspan = 2;
					tCondiCred.AddCell(celdEqx1a);
				}

					PdfPCell celdEqx3 = new PdfPCell(new Phrase("Modelo: ", TipoLetraSubTitulo));
				celdEqx3.Border = Rectangle.NO_BORDER;
				celdEqx3.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx3.Colspan = 3;
					tCondiCred.AddCell(celdEqx3);

					if (ds.Tables[8].Rows[0]["MODELO"].ToString().Trim().Length > 0)
					{
						PdfPCell celdEqx4 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["MODELO"].ToString(), letravalorA));
						
						celdEqx4.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx4.Colspan = 1;
						tCondiCred.AddCell(celdEqx4);

					PdfPCell celdEqx1b = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1b.Border = Rectangle.NO_BORDER;
					celdEqx1b.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1b.Colspan = 2;
					tCondiCred.AddCell(celdEqx1b);
				}
					else
					{
						PdfPCell celdEqx4 = new PdfPCell(new Phrase(" ", letravalorA));
						
						celdEqx4.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx4.Colspan = 1;
						tCondiCred.AddCell(celdEqx4);
					PdfPCell celdEqx1b = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1b.Border = Rectangle.NO_BORDER;
					celdEqx1b.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1b.Colspan = 2;
					tCondiCred.AddCell(celdEqx1b);
				}

					PdfPCell celdEqx5 = new PdfPCell(new Phrase("Segmentación: ", TipoLetraSubTitulo));
				celdEqx5.Border = Rectangle.NO_BORDER;
				celdEqx5.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx5.Colspan = 3;
					tCondiCred.AddCell(celdEqx5);

					if (ds.Tables[8].Rows[0]["SEGMENTACION"].ToString().Trim().Length > 0)
					{
						PdfPCell celdEqx6 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["SEGMENTACION"].ToString(), letravalorA));
					
						celdEqx6.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx6.Colspan = 1;
						tCondiCred.AddCell(celdEqx6);
					PdfPCell celdEqx1c = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1c.Border = Rectangle.NO_BORDER;
					celdEqx1c.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1c.Colspan = 2;
					tCondiCred.AddCell(celdEqx1c);
				}
					else
					{
						PdfPCell celdEqx6 = new PdfPCell(new Phrase(" ", letravalorA));
						
						celdEqx6.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx6.Colspan = 1;
						tCondiCred.AddCell(celdEqx6);
					PdfPCell celdEqx1c = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1c.Border = Rectangle.NO_BORDER;
					celdEqx1c.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1c.Colspan = 2;
					tCondiCred.AddCell(celdEqx1c);
				}

					PdfPCell celdEqx7 = new PdfPCell(new Phrase("Ingresos: ", TipoLetraSubTitulo));
				celdEqx7.Border = Rectangle.NO_BORDER;
				celdEqx7.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx7.Colspan = 3;
					tCondiCred.AddCell(celdEqx7);

					if (ds.Tables[8].Rows[0]["INGRESOS"].ToString().Trim().Length > 0)
					{
						PdfPCell celdEqx8 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["INGRESOS"].ToString(), letravalorA));
						
						celdEqx8.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx8.Colspan = 1;
						tCondiCred.AddCell(celdEqx8);
					PdfPCell celdEqx1d = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1d.Border = Rectangle.NO_BORDER;
					celdEqx1d.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1d.Colspan = 2;
					tCondiCred.AddCell(celdEqx1d);
				}
					else
					{
						PdfPCell celdEqx8 = new PdfPCell(new Phrase(" ", letravalorA));
						
						celdEqx8.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx8.Colspan = 1;
						tCondiCred.AddCell(celdEqx8);
					PdfPCell celdEqx1d = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1d.Border = Rectangle.NO_BORDER;
					celdEqx1d.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1d.Colspan = 2;
					tCondiCred.AddCell(celdEqx1d);
				}

					PdfPCell celdEqx9 = new PdfPCell(new Phrase("Resta Gasto Financiero: ", TipoLetraSubTitulo));
				celdEqx9.Border = Rectangle.NO_BORDER;
				celdEqx9.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx9.Colspan = 3;
					tCondiCred.AddCell(celdEqx9);

					if (ds.Tables[8].Rows[0]["RESTA_GASTO_FINANCIERO"].ToString().Trim().Length > 0)
					{
						PdfPCell celdEqx10 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["RESTA_GASTO_FINANCIERO"].ToString(), letravalorA));
						
						celdEqx10.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx10.Colspan = 1;
						tCondiCred.AddCell(celdEqx10);
					PdfPCell celdEqx1e = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1e.Border = Rectangle.NO_BORDER;
					celdEqx1e.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1e.Colspan = 2;
					tCondiCred.AddCell(celdEqx1e);
				}
					else
					{
						PdfPCell celdEqx10 = new PdfPCell(new Phrase(" ", letravalorA));
						
						celdEqx10.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx10.Colspan = 3;
						tCondiCred.AddCell(celdEqx10);
					}

					PdfPCell celdEqx11 = new PdfPCell(new Phrase("Capacidad de Pago: ", TipoLetraSubTitulo));
				celdEqx11.Border = Rectangle.NO_BORDER;
				celdEqx11.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx11.Colspan = 3;
					tCondiCred.AddCell(celdEqx11);

					if (ds.Tables[8].Rows[0]["CAPACIDAD_PAGO"].ToString().Trim().Length > 0)
					{
						PdfPCell celdEqx12 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["CAPACIDAD_PAGO"].ToString(), letravalorA));
						
						celdEqx12.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx12.Colspan = 1;
						tCondiCred.AddCell(celdEqx12);
					PdfPCell celdEqx1f = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1f.Border = Rectangle.NO_BORDER;
					celdEqx1f.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1f.Colspan = 2;
					tCondiCred.AddCell(celdEqx1f);
				}
					else
					{
						PdfPCell celdEqx12 = new PdfPCell(new Phrase(" ", letravalorA));
						
						celdEqx12.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx12.Colspan = 1;
						tCondiCred.AddCell(celdEqx12);
					PdfPCell celdEqx1f = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1f.Border = Rectangle.NO_BORDER;
					celdEqx1f.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1f.Colspan = 2;
					tCondiCred.AddCell(celdEqx1f);
				}

					PdfPCell celdEqx13 = new PdfPCell(new Phrase("Modelo de tarjeta: ", TipoLetraSubTitulo));
				celdEqx13.Border = Rectangle.NO_BORDER;
				celdEqx13.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx13.Colspan = 3;
					tCondiCred.AddCell(celdEqx13);

					if (ds.Tables[8].Rows[0]["MODELO_TARJETA"].ToString().Trim().Length > 0)
					{
						PdfPCell celdEqx14 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["MODELO_TARJETA"].ToString(), letravalorA));
						
						celdEqx14.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx14.Colspan = 1;
						tCondiCred.AddCell(celdEqx14);
					PdfPCell celdEqx1g = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1g.Border = Rectangle.NO_BORDER;
					celdEqx1g.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1g.Colspan = 3;
					tCondiCred.AddCell(celdEqx1g);
				}
					else
					{
						PdfPCell celdEqx14 = new PdfPCell(new Phrase(" ", letravalorA));
						
						celdEqx14.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx14.Colspan = 1;
						tCondiCred.AddCell(celdEqx14);
					PdfPCell celdEqx1g = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1g.Border = Rectangle.NO_BORDER;
					celdEqx1g.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1g.Colspan = 3;
					tCondiCred.AddCell(celdEqx1g);
				}

					PdfPCell celdEqx15 = new PdfPCell(new Phrase("Cupo Sugerido: ", TipoLetraSubTitulo));
				celdEqx15.Border = Rectangle.NO_BORDER;
				celdEqx15.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx15.Colspan = 3;
					tCondiCred.AddCell(celdEqx15);

					if (ds.Tables[8].Rows[0]["CUPO_SUGERIDO"].ToString().Trim().Length > 0)
					{
						PdfPCell celdEqx16 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["CUPO_SUGERIDO"].ToString().Trim(), letravalorA));
						
						celdEqx16.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx16.Colspan = 1;
						tCondiCred.AddCell(celdEqx16);
					PdfPCell celdEqx1h = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1h.Border = Rectangle.NO_BORDER;
					celdEqx1h.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1h.Colspan = 2;
					tCondiCred.AddCell(celdEqx1h);
				}
					else
					{
						PdfPCell celdEqx16 = new PdfPCell(new Phrase(" ", letravalorA));
						
						celdEqx16.HorizontalAlignment = Element.ALIGN_LEFT;
						celdEqx16.Colspan = 1;
						tCondiCred.AddCell(celdEqx16);
					PdfPCell celdEqx1h = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdEqx1h.Border = Rectangle.NO_BORDER;
					celdEqx1h.HorizontalAlignment = Element.ALIGN_RIGHT;
					celdEqx1h.Colspan = 2;
					tCondiCred.AddCell(celdEqx1h);
				}

					PdfPCell celda1b = new PdfPCell((tCondiCred));
					celda1b.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celda1b.BorderWidth = 0;
					celda1b.UseVariableBorders = true;
					celda1b.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
					celda1b.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
					celda1b.BorderColorBottom = iTextSharp.text.BaseColor.BLACK; //new BaseColor(252, 228, 214);

					tCuadroCondicionCred.AddCell(celda1b);
					Doc.Add(tCuadroCondicionCred);

					//*********************FIN CONDICIONES DEL CRÉDITO******************************

					//********************  INICIO  CARACTER  ************************
					try
					{
						PdfPTable tCuadroCaracter = new PdfPTable(1);
						tCuadroCaracter.WidthPercentage = 100;
						tCuadroCaracter.HorizontalAlignment = 0;
						float[] widthstCuadroCaracter = new float[] { .5f };
						tCuadroCaracter.SetWidths(widthstCuadroCaracter);

						PdfPTable tTitCarac = new PdfPTable(1);
						tTitCarac.WidthPercentage = 100;
						tTitCarac.TotalWidth = page.Width - 90;
						tTitCarac.HorizontalAlignment = 0;
						float[] widthstTitCarac = new float[] { .2f, };
						tTitCarac.SetWidths(widthstTitCarac);

						PdfPTable tInfTecCarc = new PdfPTable(7);
						tInfTecCarc.WidthPercentage = 100;
						tInfTecCarc.HorizontalAlignment = 0;
						float[] widthstInfTecCarc = new float[] { .04f, .06f, .28f, .03f, .28f, .01f, .07f };
						tInfTecCarc.SetWidths(widthstInfTecCarc);

						decimal dPromAtrasoCrea = 0, dCuotaMayor = 0, dPromAtrasoCreaG = 0, dCuotaMayorG = 0, dNroCreditos = 0, dNroCreditosG = 0, dPromedio = 0, dPromedioG = 0, dCodigoGarrante, dCredAldia = 0, dCredAldiaG = 0;

						DataSet dsGar = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).DatosSolicitudTarjeta("1", codigoSocio, codigoSolicitud, out sError);

						if (dsGar.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
						{
							DataSet dtFluFinGar = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).DatosSolicitudTarjeta("1", codigoSocio, codigoSolicitud, out sError);

							dCodigoGarrante = Convert.ToDecimal(dsGar.Tables[0].Rows[0]["codigo_socio_garante"].ToString());
						}
						else
						{
							dCodigoGarrante = 0;
						}


						if (dsGar.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S")) // CON GARANTIAS >> TITULAR Y GARANTE
						{
							PdfPCell celtitCar = new PdfPCell(new Phrase(" ", letravalor));
							celtitCar.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celtitCar.BackgroundColor = new BaseColor(36, 113, 163);
							celtitCar.HorizontalAlignment = Element.ALIGN_CENTER;
							tTitCarac.AddCell(celtitCar);

							PdfPCell celCarac0 = new PdfPCell(new Phrase("Titular", letravalor));
							celCarac0.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCarac0.BackgroundColor = new BaseColor(226, 239, 218);
							celCarac0.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
							celCarac0.HorizontalAlignment = Element.ALIGN_CENTER;
							celCarac0.Colspan = 4;
							tInfTecCarc.AddCell(celCarac0);

							PdfPCell celCarac0a = new PdfPCell(new Phrase("Garante", letravalor));
							celCarac0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCarac0a.BackgroundColor = new BaseColor(226, 239, 218);
							celCarac0a.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
							celCarac0a.HorizontalAlignment = Element.ALIGN_CENTER;
							celCarac0a.Colspan = 3;
							tInfTecCarc.AddCell(celCarac0a);

						PdfPCell celCaracx = new PdfPCell(new Phrase(" ", letravalor));
						celCaracx.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celCaracx.BackgroundColor = new BaseColor(226, 239, 218);
						celCaracx.VerticalAlignment = Element.ALIGN_CENTER;
						//celCarac.Rotation = -270;
						celCaracx.Rowspan = 4;
						tInfTecCarc.AddCell(celCaracx);

						PdfPCell celCarac = new PdfPCell(new Phrase("\n\n\n\n                                        CARÁCTER", letravalor));
							celCarac.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCarac.BackgroundColor = new BaseColor(226, 239, 218);
							celCarac.VerticalAlignment = Element.ALIGN_CENTER;
							//celCarac.Rotation = -270;
							celCarac.Rowspan = 4;
							tInfTecCarc.AddCell(celCarac);

							PdfPCell celCarac1 = new PdfPCell(new Phrase("Calificación Central de Riesgos Titular", letravalor));
							celCarac1.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCarac1.BackgroundColor = new BaseColor(226, 239, 218);
							celCarac1.HorizontalAlignment = Element.ALIGN_RIGHT;
							tInfTecCarc.AddCell(celCarac1);

							

							////CALIFICACION RIESGO GARANTE
							PdfPCell celCarac3 = new PdfPCell(new Phrase("Calificación Central de Riesgos Garante", letravalor));
							celCarac3.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCarac3.BackgroundColor = new BaseColor(226, 239, 218);
							celCarac3.HorizontalAlignment = Element.ALIGN_RIGHT;
							tInfTecCarc.AddCell(celCarac3);

							

							///NUMERO CREDITOS OTORGADOS TITULAR
							PdfPCell celCarac8 = new PdfPCell(new Phrase("No. de Créditos Otorgados", letravalor));
							celCarac8.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCarac8.BackgroundColor = new BaseColor(226, 239, 218);
							celCarac8.HorizontalAlignment = Element.ALIGN_RIGHT;
							tInfTecCarc.AddCell(celCarac8);

							if (Convert.ToDecimal(dNroCreditos) >= 2)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dNroCreditos) == 1)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\amarillo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dNroCreditos) < 0)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\rojo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dNroCreditos) == 0)
							{
								if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
								{
									iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
									imagen.BorderWidth = 0;
									imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
									imagen.UseVariableBorders = true;
									imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
									float percentage = 0.0f;
									percentage = 100 / imagen.Width;
									imagen.ScalePercent(percentage * 100);
									imagen.ScaleAbsolute(10, 10);

									PdfPCell celdaImg = new PdfPCell((imagen));
									celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
									celdaImg.UseVariableBorders = true;
									//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
									celdaImg.PaddingTop = 1f;
									tInfTecCarc.AddCell(celdaImg);
								}
								else
								{
									PdfPCell celVacia = new PdfPCell(new Phrase(" ", letravalor));
									celVacia.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celVacia.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celVacia);
								}
							}


							if (Convert.ToDecimal(dNroCreditos) == 0)
							{
								if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
								{
									PdfPCell celCarac9 = new PdfPCell(new Phrase(" " + dNroCreditos, letravalor));
									celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCarac9.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCarac9);
								}
								else
								{
									PdfPCell celCarac9 = new PdfPCell(new Phrase(" ", letravalor));
									celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCarac9.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCarac9);
								}
							}
							else
							{
								PdfPCell celCarac9 = new PdfPCell(new Phrase("" + dNroCreditos, letravalor));
								celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCarac9.HorizontalAlignment = Element.ALIGN_RIGHT;
								tInfTecCarc.AddCell(celCarac9);
							} ///NUMERO DE CREDITOS OTORGADOS GARANTE
							PdfPCell celCaracA = new PdfPCell(new Phrase("No. de Créditos Otorgados", letravalor));
							celCaracA.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCaracA.BackgroundColor = new BaseColor(226, 239, 218);
							celCaracA.HorizontalAlignment = Element.ALIGN_RIGHT;
							tInfTecCarc.AddCell(celCaracA);

							if (Convert.ToDecimal(dNroCreditosG) >= 2)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dNroCreditosG) == 1)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\amarillo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dNroCreditosG) < 0)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\rojo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dNroCreditosG) == 0)
							{
								if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
								{
									iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
									imagen.BorderWidth = 0;
									imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
									imagen.UseVariableBorders = true;
									imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
									float percentage = 0.0f;
									percentage = 100 / imagen.Width;
									imagen.ScalePercent(percentage * 100);
									imagen.ScaleAbsolute(10, 10);

									PdfPCell celdaImg = new PdfPCell((imagen));
									celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
									celdaImg.UseVariableBorders = true;
									//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
									celdaImg.PaddingTop = 1f;
									tInfTecCarc.AddCell(celdaImg);
								}
								else
								{
									PdfPCell celVacia = new PdfPCell(new Phrase(" ", letravalor));
									celVacia.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celVacia.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celVacia);
								}
							}

							if (Convert.ToDecimal(dNroCreditosG) == 0)
							{
								if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
								{
									PdfPCell celCaracB = new PdfPCell(new Phrase(" " + dNroCreditosG, letravalor));
									celCaracB.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracB.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracB);
								}
								else
								{
									PdfPCell celCaracB = new PdfPCell(new Phrase(" ", letravalor));
									celCaracB.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracB.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracB);
								}
							}
							else
							{
								PdfPCell celCaracB = new PdfPCell(new Phrase("" + dNroCreditosG, letravalor));
								celCaracB.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCaracB.HorizontalAlignment = Element.ALIGN_RIGHT;
								tInfTecCarc.AddCell(celCaracB);
							}
							///
							///PROMEDIO DE ATRASOS TITULAR
							PdfPCell celCaracC = new PdfPCell(new Phrase("Promedio de Atrasos en CREA", letravalor));
							celCaracC.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCaracC.BackgroundColor = new BaseColor(226, 239, 218);
							celCaracC.HorizontalAlignment = Element.ALIGN_RIGHT;
							tInfTecCarc.AddCell(celCaracC);

							if (Convert.ToDecimal(dPromAtrasoCrea) >= Convert.ToDecimal("0.01") && Convert.ToDecimal(dPromAtrasoCrea) <= Convert.ToDecimal("4.99"))
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dPromAtrasoCrea) >= 5 && Convert.ToDecimal(dPromAtrasoCrea) <= Convert.ToDecimal("9.99"))
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\amarillo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dPromAtrasoCrea) >= 10)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\rojo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dPromAtrasoCrea) == 0)
							{
								if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
								{
									iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
									imagen.BorderWidth = 0;
									imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
									imagen.UseVariableBorders = true;
									imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
									float percentage = 0.0f;
									percentage = 100 / imagen.Width;
									imagen.ScalePercent(percentage * 100);
									imagen.ScaleAbsolute(10, 10);

									PdfPCell celdaImg = new PdfPCell((imagen));
									celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
									celdaImg.UseVariableBorders = true;
									//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
									celdaImg.PaddingTop = 1f;
									tInfTecCarc.AddCell(celdaImg);
								}
								else
								{
									PdfPCell celVacia = new PdfPCell(new Phrase(" ", letravalor));
									celVacia.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celVacia.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celVacia);
								}
							}

							if (Convert.ToDecimal(dPromAtrasoCrea) == 0)
							{
								if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
								{
									PdfPCell celCaracD = new PdfPCell(new Phrase(" " + dPromAtrasoCrea, letravalor));
									celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracD.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracD);
								}
								else
								{
									PdfPCell celCaracD = new PdfPCell(new Phrase(" ", letravalor));
									celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracD.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracD);
								}
							}
							else
							{
								PdfPCell celCaracD = new PdfPCell(new Phrase("" + dPromAtrasoCrea, letravalor));
								celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCaracD.HorizontalAlignment = Element.ALIGN_RIGHT;
								tInfTecCarc.AddCell(celCaracD);
							}

							///PROMEDIO DE ATRASOS GARANTE
							PdfPCell celCaracE = new PdfPCell(new Phrase("Promedio de Atrasos en CREA", letravalor));
							celCaracE.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCaracE.BackgroundColor = new BaseColor(226, 239, 218);
							celCaracE.HorizontalAlignment = Element.ALIGN_RIGHT;
							tInfTecCarc.AddCell(celCaracE);


							if (Convert.ToDecimal(dPromAtrasoCreaG) >= Convert.ToDecimal("0.01") && Convert.ToDecimal(dPromAtrasoCreaG) <= Convert.ToDecimal("4.99"))
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dPromAtrasoCreaG) >= 5 && Convert.ToDecimal(dPromAtrasoCreaG) <= Convert.ToDecimal("9.99"))
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\amarillo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dPromAtrasoCreaG) >= 10)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\rojo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dPromAtrasoCreaG) == 0)
							{
								if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
								{
									iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
									imagen.BorderWidth = 0;
									imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
									imagen.UseVariableBorders = true;
									imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
									float percentage = 0.0f;
									percentage = 100 / imagen.Width;
									imagen.ScalePercent(percentage * 100);
									imagen.ScaleAbsolute(10, 10);

									PdfPCell celdaImg = new PdfPCell((imagen));
									celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
									celdaImg.UseVariableBorders = true;
									//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
									celdaImg.PaddingTop = 1f;
									tInfTecCarc.AddCell(celdaImg);
								}
								else
								{
									PdfPCell celVacia = new PdfPCell(new Phrase(" ", letravalor));
									celVacia.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celVacia.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celVacia);
								}
							}

							if (Convert.ToDecimal(dPromAtrasoCreaG) == 0)
							{
								if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
								{
									PdfPCell celCaracF = new PdfPCell(new Phrase(" " + dPromAtrasoCreaG, letravalor));
									celCaracF.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracF.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracF);
								}
								else
								{
									PdfPCell celCaracF = new PdfPCell(new Phrase(" ", letravalor));
									celCaracF.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracF.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracF);
								}
							}
							else
							{
								PdfPCell celCaracF = new PdfPCell(new Phrase("" + dPromAtrasoCreaG, letravalor));
								celCaracF.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCaracF.HorizontalAlignment = Element.ALIGN_RIGHT;
								tInfTecCarc.AddCell(celCaracF);
							}

							///CUOTA CON MAYOR MORA TITULAR
							PdfPCell celCaracG = new PdfPCell(new Phrase("Cuota con mayor mora en días", letravalor));
							celCaracG.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCaracG.BackgroundColor = new BaseColor(226, 239, 218);
							celCaracG.HorizontalAlignment = Element.ALIGN_RIGHT;
							tInfTecCarc.AddCell(celCaracG);

							if (Convert.ToDecimal(dCuotaMayor) >= 1 && Convert.ToDecimal(dCuotaMayor) <= 9)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dCuotaMayor) >= 10 && Convert.ToDecimal(dCuotaMayor) <= 14)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\amarillo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dCuotaMayor) >= 15)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\rojo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dCuotaMayor) == 0)
							{
								if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
								{
									iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
									imagen.BorderWidth = 0;
									imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
									imagen.UseVariableBorders = true;
									imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
									float percentage = 0.0f;
									percentage = 100 / imagen.Width;
									imagen.ScalePercent(percentage * 100);
									imagen.ScaleAbsolute(10, 10);

									PdfPCell celdaImg = new PdfPCell((imagen));
									celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
									celdaImg.UseVariableBorders = true;
									//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
									celdaImg.PaddingTop = 1f;
									tInfTecCarc.AddCell(celdaImg);
								}
								else
								{
									PdfPCell celVacia = new PdfPCell(new Phrase(" ", letravalor));
									celVacia.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celVacia.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celVacia);
								}
							}
							if (Convert.ToDecimal(dCuotaMayor) == 0)
							{
								if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
								{
									PdfPCell celCaracH = new PdfPCell(new Phrase(" " + dCuotaMayor, letravalor));
									celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracH.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracH);
								}
								else
								{
									PdfPCell celCaracH = new PdfPCell(new Phrase(" ", letravalor));
									celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracH.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracH);
								}
							}
							else
							{
								PdfPCell celCaracH = new PdfPCell(new Phrase("" + dCuotaMayor, letravalor));
								celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCaracH.HorizontalAlignment = Element.ALIGN_RIGHT;
								tInfTecCarc.AddCell(celCaracH);
							}

							///CUOTA CON MAYOR MORA EN DIAS GARANTE
							PdfPCell celCaracI = new PdfPCell(new Phrase("Cuota con mayor mora en días", letravalor));  //Garante
							celCaracI.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCaracI.BackgroundColor = new BaseColor(226, 239, 218);
							celCaracI.HorizontalAlignment = Element.ALIGN_RIGHT;
							tInfTecCarc.AddCell(celCaracI);

							if (Convert.ToDecimal(dCuotaMayorG) >= 1 && Convert.ToDecimal(dCuotaMayorG) <= 9)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dCuotaMayorG) >= 10 && Convert.ToDecimal(dCuotaMayorG) <= 14)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\amarillo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dCuotaMayorG) >= 15)
							{
								iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\rojo.png");
								imagen.BorderWidth = 0;
								imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
								imagen.UseVariableBorders = true;
								imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
								float percentage = 0.0f;
								percentage = 100 / imagen.Width;
								imagen.ScalePercent(percentage * 100);
								imagen.ScaleAbsolute(10, 10);

								PdfPCell celdaImg = new PdfPCell((imagen));
								celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
								celdaImg.UseVariableBorders = true;
								//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
								celdaImg.PaddingTop = 1f;
								tInfTecCarc.AddCell(celdaImg);
							}

							if (Convert.ToDecimal(dCuotaMayorG) == 0)
							{
								if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
								{
									iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\verde.png");
									imagen.BorderWidth = 0;
									imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
									imagen.UseVariableBorders = true;
									imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									//imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
									float percentage = 0.0f;
									percentage = 100 / imagen.Width;
									imagen.ScalePercent(percentage * 100);
									imagen.ScaleAbsolute(10, 10);

									PdfPCell celdaImg = new PdfPCell((imagen));
									celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
									celdaImg.UseVariableBorders = true;
									//celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
									celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
									celdaImg.PaddingTop = 1f;
									tInfTecCarc.AddCell(celdaImg);
								}
								else
								{
									PdfPCell celVacia = new PdfPCell(new Phrase(" ", letravalor));
									celVacia.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celVacia.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celVacia);
								}

							}

							if (Convert.ToDecimal(dCuotaMayorG) == 0)
							{
								if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
								{
									PdfPCell celCaracJ = new PdfPCell(new Phrase(" " + dCuotaMayorG, letravalor));
									celCaracJ.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracJ.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracJ);
								}
								else
								{
									PdfPCell celCaracJ = new PdfPCell(new Phrase(" ", letravalor));
									celCaracJ.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracJ.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfTecCarc.AddCell(celCaracJ);
								}
							}
							else
							{
								PdfPCell celCaracJ = new PdfPCell(new Phrase("" + dCuotaMayorG, letravalor));
								celCaracJ.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCaracJ.HorizontalAlignment = Element.ALIGN_RIGHT;
								tInfTecCarc.AddCell(celCaracJ);
							}

						}
						else ////SIN GARANTIAS >> SOLO TITULAR
						{
							PdfPCell celtitCar = new PdfPCell(new Phrase(" ", letravalor));
							celtitCar.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celtitCar.BackgroundColor = new BaseColor(36, 113, 163);
							celtitCar.HorizontalAlignment = Element.ALIGN_CENTER;
							tTitCarac.AddCell(celtitCar);

						Font TipoLetraSubTituloC = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

						PdfPCell celCarac0A = new PdfPCell(new Phrase("______________________________________________________________________________________________________________", TipoLetraSubTituloC));
						celCarac0A.Border = Rectangle.NO_BORDER;
						celCarac0A.HorizontalAlignment = Element.ALIGN_CENTER;
						celCarac0A.Colspan = 7;
						tInfTecCarc.AddCell(celCarac0A);


						PdfPCell celCarac0B = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
						celCarac0B.Border = Rectangle.NO_BORDER;
						celCarac0B.HorizontalAlignment = Element.ALIGN_CENTER;
						celCarac0B.Colspan = 7;
						tInfTecCarc.AddCell(celCarac0B);

						

						PdfPCell celCarac0 = new PdfPCell(new Phrase("ANALISIS DE LAS 5 C'S", TipoLetraSubTituloA));
						celCarac0.Border = Rectangle.NO_BORDER;
						celCarac0.HorizontalAlignment = Element.ALIGN_CENTER;
							celCarac0.Colspan = 7;
							tInfTecCarc.AddCell(celCarac0);



						PdfPCell celCarac0C = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
						celCarac0C.Border = Rectangle.NO_BORDER;
						celCarac0C.HorizontalAlignment = Element.ALIGN_CENTER;
						celCarac0C.Colspan = 7;
						tInfTecCarc.AddCell(celCarac0C);

						PdfPCell celCaracx2 = new PdfPCell(new Phrase(" ", letravalor));
						celCaracx2.Border = Rectangle.NO_BORDER;
						
						celCaracx2.VerticalAlignment = Element.ALIGN_CENTER;
						//celCarac.Rotation = -270;
						celCaracx2.Rowspan = 4;
						tInfTecCarc.AddCell(celCaracx2);


						PdfPCell celCarac = new PdfPCell(new Phrase("\n CARÁCTER  ", letravalor));
						celCarac.Border = Rectangle.NO_BORDER;
						celCarac.HorizontalAlignment = Element.ALIGN_LEFT;
							//celCarac.Rotation = -270;
							celCarac.Rowspan = 4;
							tInfTecCarc.AddCell(celCarac);

							PdfPCell celCarac1 = new PdfPCell(new Phrase("Calificación Central de Riesgos Titular", letravalor));
						celCarac1.Border = Rectangle.NO_BORDER;
						celCarac1.HorizontalAlignment = Element.ALIGN_RIGHT;
							celCarac1.Colspan = 2;
							tInfTecCarc.AddCell(celCarac1);





							PdfPCell celCarac9a = new PdfPCell(new Phrase(" ", letravalor));
							celCarac9a.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celCarac9a.HorizontalAlignment = Element.ALIGN_LEFT;
							celCarac9a.Colspan = 2;
							tInfTecCarc.AddCell(celCarac9a);
						PdfPCell celCarac9z = new PdfPCell(new Phrase(" ", letravalor));
						celCarac9z.Border = Rectangle.NO_BORDER;
						celCarac9z.HorizontalAlignment = Element.ALIGN_LEFT;
						celCarac9z.Colspan = 2;
						tInfTecCarc.AddCell(celCarac9z);



						PdfPCell celCarac1a = new PdfPCell(new Phrase("Nro de Creditos otorgados", letravalor));
						celCarac1a.Border = Rectangle.NO_BORDER;
						celCarac1a.HorizontalAlignment = Element.ALIGN_RIGHT;
							celCarac1a.Colspan = 2;
							tInfTecCarc.AddCell(celCarac1a);

							if (Convert.ToDecimal(dNroCreditos) == 0)
							{
								PdfPCell celCarac9 = new PdfPCell(new Phrase(" ", letravalor));
								celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCarac9.HorizontalAlignment = Element.ALIGN_LEFT;
								celCarac9.Colspan = 2;
								tInfTecCarc.AddCell(celCarac9);
							PdfPCell celCarac91 = new PdfPCell(new Phrase(" ", letravalor));
							celCarac91.Border = Rectangle.NO_BORDER;
							celCarac91.HorizontalAlignment = Element.ALIGN_LEFT;
							celCarac91.Colspan = 2;
							tInfTecCarc.AddCell(celCarac91);
						}
							else
							{
								PdfPCell celCarac9 = new PdfPCell(new Phrase("" + dNroCreditos, letravalor));
								celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCarac9.HorizontalAlignment = Element.ALIGN_LEFT;
								celCarac9.Colspan = 2;
								tInfTecCarc.AddCell(celCarac9);
							PdfPCell celCarac92 = new PdfPCell(new Phrase("" + dNroCreditos, letravalor));
							celCarac92.Border = Rectangle.NO_BORDER;
							celCarac92.HorizontalAlignment = Element.ALIGN_LEFT;
							celCarac92.Colspan = 2;
							tInfTecCarc.AddCell(celCarac92);
						}

							PdfPCell celCaracC = new PdfPCell(new Phrase("Promedio de Atrasos en CREA", letravalor));
						celCaracC.Border = Rectangle.NO_BORDER;
						celCaracC.HorizontalAlignment = Element.ALIGN_RIGHT;
							celCaracC.Colspan = 2;
							tInfTecCarc.AddCell(celCaracC);

							if (Convert.ToDecimal(dPromAtrasoCrea) == 0)
							{
								if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
								{
									PdfPCell celCaracD = new PdfPCell(new Phrase(" " + dPromAtrasoCrea, letravalor));
									celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
									celCaracD.Colspan = 2;
									tInfTecCarc.AddCell(celCaracD);
								PdfPCell celCarac9z1 = new PdfPCell(new Phrase(" ", letravalor));
								celCarac9z1.Border = Rectangle.NO_BORDER;
								celCarac9z1.HorizontalAlignment = Element.ALIGN_LEFT;
								celCarac9z1.Colspan = 2;
								tInfTecCarc.AddCell(celCarac9z1);
							}
								else
								{
									PdfPCell celCaracD = new PdfPCell(new Phrase(" ", letravalor));
									celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
									celCaracD.Colspan = 2;
									tInfTecCarc.AddCell(celCaracD);
								PdfPCell celCarac9z1 = new PdfPCell(new Phrase(" ", letravalor));
								celCarac9z1.Border = Rectangle.NO_BORDER;
								celCarac9z1.HorizontalAlignment = Element.ALIGN_LEFT;
								celCarac9z1.Colspan = 2;
								tInfTecCarc.AddCell(celCarac9z1);
							}
							}
							else
							{
								PdfPCell celCaracD = new PdfPCell(new Phrase("" + dPromAtrasoCrea, letravalor));
								celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
								celCaracD.Colspan = 2;
								tInfTecCarc.AddCell(celCaracD);
							PdfPCell celCarac9z2 = new PdfPCell(new Phrase(" ", letravalor));
							celCarac9z2.Border = Rectangle.NO_BORDER;
							celCarac9z2.HorizontalAlignment = Element.ALIGN_LEFT;
							celCarac9z2.Colspan = 2;
							tInfTecCarc.AddCell(celCarac9z2);
						}

							PdfPCell celCaracG = new PdfPCell(new Phrase("Cuota con mayor mora en días", letravalor));
						celCaracG.Border = Rectangle.NO_BORDER;
						celCaracG.HorizontalAlignment = Element.ALIGN_RIGHT;
							celCaracG.Colspan = 2;
							tInfTecCarc.AddCell(celCaracG);

							if (Convert.ToDecimal(dCuotaMayor) == 0)
							{
								if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
								{
									PdfPCell celCaracH = new PdfPCell(new Phrase(" " + dCuotaMayor, letravalor));
									celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
									celCaracH.Colspan = 2;
									tInfTecCarc.AddCell(celCaracH);
								PdfPCell celCarac9z3 = new PdfPCell(new Phrase(" ", letravalor));
								celCarac9z3.Border = Rectangle.NO_BORDER;
								celCarac9z3.HorizontalAlignment = Element.ALIGN_LEFT;
								celCarac9z3.Colspan = 3;
								tInfTecCarc.AddCell(celCarac9z3);
							}
								else
								{
									PdfPCell celCaracH = new PdfPCell(new Phrase(" ", letravalor));
									celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
									celCaracH.Colspan = 2;
									tInfTecCarc.AddCell(celCaracH);
								PdfPCell celCarac9z3 = new PdfPCell(new Phrase(" ", letravalor));
								celCarac9z3.Border = Rectangle.NO_BORDER;
								celCarac9z3.HorizontalAlignment = Element.ALIGN_LEFT;
								celCarac9z3.Colspan = 3;
								tInfTecCarc.AddCell(celCarac9z3);
							}
							}
							else
							{
								PdfPCell celCaracH = new PdfPCell(new Phrase("" + dCuotaMayor, letravalor));
								celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
								celCaracH.Colspan = 2;
								tInfTecCarc.AddCell(celCaracH);
							PdfPCell celCarac9z3 = new PdfPCell(new Phrase(" ", letravalor));
							celCarac9z3.Border = Rectangle.NO_BORDER;
							celCarac9z3.HorizontalAlignment = Element.ALIGN_LEFT;
							celCarac9z3.Colspan = 3;
							tInfTecCarc.AddCell(celCarac9z3);
						}

						}


					PdfPCell celbas4Z = new PdfPCell(new Phrase(" ", letravalor));
					celbas4Z.Border = Rectangle.NO_BORDER;
					celbas4Z.HorizontalAlignment = Element.ALIGN_LEFT;
					celbas4Z.Colspan = 7;
					tInfTecCarc.AddCell(celbas4Z);





					Font TipoLetraSubTituloG = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

					PdfPCell celCarac0A2 = new PdfPCell(new Phrase("______________________________________________________________________________________________________________", TipoLetraSubTituloG));
					celCarac0A2.Border = Rectangle.NO_BORDER;
					celCarac0A2.HorizontalAlignment = Element.ALIGN_CENTER;
					celCarac0A2.Colspan = 7;
					tInfTecCarc.AddCell(celCarac0A2);


					PdfPCell celdAux61Z = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
					celdAux61Z.Border = Rectangle.NO_BORDER;
					celdAux61Z.HorizontalAlignment = Element.ALIGN_CENTER;
					celdAux61Z.Colspan = 7;
					tInfTecCarc.AddCell(celdAux61Z);

					PdfPCell celdaCar = new PdfPCell((tInfTecCarc));
						celdaCar.BorderColor = new BaseColor(36, 113, 163);
						celdaCar.UseVariableBorders = true;
						celdaCar.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
						celdaCar.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
						celdaCar.BorderWidth = 0;

						tCuadroCaracter.AddCell(celdaCar);
						Doc.Add(tCuadroCaracter);
					}
					catch { }

					//********************   FIN CARCACTER   ************************

				}
				catch (Exception ex)
				{
					OKMessageBox1.ShowMessage("" + ex, "Exception : ACTA CREDITO");
					Doc.Close();
					return null;
				}
				//****************************FIN INFORMACIÓN DEUDOR************************


				//***************************SITUACION FINANCIERA ECONIMICA*************

				/// **************************  COLATERAL *************************************

				string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos;
				string sPatrimonioG1, sIngresosG1, EgresosG1;
				string sCodigoSocioGarante1, sCedulaGarante1, sTotalActivos1, sTotalPasivos1, sTotalIngresos1 = "", sTotalEgresos1, sTotalImgMenosGastos1, sPatrimonio1;
				string Mensaje;
				decimal sTotCasa = 0, dIngresos = 0, dEgresos = 0, sTotVehiculo = 0, sTotInversiones = 0, sTotTerreno = 0, sCompromisoCentralTit = 0, dPensionesAlimenticiasTitular = 0;


				DataSet dtFluFin = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).DatosSolicitudTarjeta("1", codigoSocio, codigoSolicitud, out sError);

				for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
				{
					if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.05"))// || dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
					{
						sTotTerreno = sTotTerreno + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
					}

					if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
					{
						sTotCasa = sTotCasa + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
					}

					if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.07"))
					{
						sTotVehiculo = sTotVehiculo + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
					}

					//1.01.02.001
					if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.05")//|| dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString() != "1.02.06" || dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString() != "1.02.07")
					{
						if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.06")
						{
							if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.07")
							{
								sTotInversiones = sTotInversiones + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
							}
						}
					}
				}

				for (int i = 0; i < dtFluFin.Tables[5].Rows.Count; i++)
				{
					if (dtFluFin.Tables[5].Rows[i]["CUE_CODIGO"].ToString().Equals("5.08"))// || dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
					{
						sCompromisoCentralTit = sCompromisoCentralTit + Convert.ToDecimal(dtFluFin.Tables[5].Rows[i]["VALOR_EGRESO"].ToString());
					}

					if (dtFluFin.Tables[5].Rows[i]["CUE_CODIGO"].ToString().Equals("5.12"))//--PENSIONES ALIMENTICIAS TITULAR
					{
						dPensionesAlimenticiasTitular = Convert.ToDecimal(dtFluFin.Tables[5].Rows[i]["VALOR_EGRESO"].ToString());
					}
				}

				DataSet dsGar1 = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).DatosSolicitudTarjeta("1", codigoSocio, codigoSolicitud, out sError);
				decimal sTotCasaG = 0, sTotVehiculoG = 0, sTotInversionesG = 0, sTotTerrenoG = 0, sCompromisoCentralGar = 0;


				if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
				{
					for (int i = 0; i < dsGar1.Tables[4].Rows.Count; i++)
					{
						if (dsGar1.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.05"))
						{
							sTotTerrenoG = sTotTerrenoG + Convert.ToDecimal(dsGar1.Tables[4].Rows[i]["VALOR"].ToString());
						}

						if (dsGar1.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
						{
							sTotCasaG = sTotCasaG + Convert.ToDecimal(dsGar1.Tables[4].Rows[i]["VALOR"].ToString());
						}

						if (dsGar1.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.07"))
						{
							sTotVehiculoG = sTotVehiculoG + Convert.ToDecimal(dsGar1.Tables[4].Rows[i]["VALOR"].ToString());
						}

						if (dsGar1.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.05")
						{
							if (dsGar1.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.06")
							{
								if (dsGar1.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.07")
								{
									sTotInversionesG = sTotInversionesG + Convert.ToDecimal(dsGar1.Tables[4].Rows[i]["VALOR"].ToString());
								}
							}
						}
					}

					for (int i = 0; i < dsGar1.Tables[5].Rows.Count; i++)
					{
						if (dsGar1.Tables[5].Rows[i]["CUE_CODIGO"].ToString().Equals("5.08"))// || dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
						{
							sCompromisoCentralGar = sCompromisoCentralGar + Convert.ToDecimal(dsGar1.Tables[5].Rows[i]["VALOR_EGRESO"].ToString());
						}
					}
				}

				Font letraColateral = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);
			Font letraColateralA = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD);
			Font letraColateralX = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD);
			Font letraColateralRojo = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD, BaseColor.RED);

				PdfPTable tCuadroColateral = new PdfPTable(1);
				tCuadroColateral.WidthPercentage = 100;
				tCuadroColateral.HorizontalAlignment = 0;
				float[] widthstCuadroColateral = new float[] { .5f };
				tCuadroColateral.SetWidths(widthstCuadroColateral);



			PdfPTable tCuadroColateral2 = new PdfPTable(1);
			tCuadroColateral2.WidthPercentage = 100;
			tCuadroColateral2.HorizontalAlignment = 0;
			float[] widthstCuadroColateral2 = new float[] { .5f };
			tCuadroColateral.SetWidths(widthstCuadroColateral2);
			PdfPTable tColateral = new PdfPTable(7);
				tColateral.WidthPercentage = 100;
				tColateral.TotalWidth = page.Width - 90;
				tColateral.HorizontalAlignment = 0;
				float[] widthstColateral = new float[] { .19f, .1f, .1f, .1f, .1f, .1f, .1f };
				tColateral.SetWidths(widthstColateral);

				PdfPCell celCol = new PdfPCell(new Phrase("COLATERAL TITULAR", letraColateralX));
			celCol.Border = Rectangle.NO_BORDER;

			celCol.HorizontalAlignment = Element.ALIGN_CENTER;
				celCol.VerticalAlignment = Element.ALIGN_CENTER;
				celCol.Rowspan = 3;
				tColateral.AddCell(celCol);


				PdfPCell celCol1 = new PdfPCell(new Phrase("CASA : ", letraColateralX));
			celCol1.Border = Rectangle.NO_BORDER;
			celCol1.HorizontalAlignment = Element.ALIGN_RIGHT;
				tColateral.AddCell(celCol1);

				PdfPCell celCol2 = new PdfPCell(new Phrase("$  " + sTotCasa.ToString("###,##0.00"), letraColateral));
				celCol2.BorderColor = iTextSharp.text.BaseColor.BLACK;
				//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
				celCol2.HorizontalAlignment = Element.ALIGN_RIGHT;
			celCol2.Colspan = 1;
			tColateral.AddCell(celCol2);

				PdfPCell celCol3 = new PdfPCell(new Phrase("TERRENO ", letraColateralX));
			celCol3.Border = Rectangle.NO_BORDER;
			celCol3.HorizontalAlignment = Element.ALIGN_RIGHT;
				tColateral.AddCell(celCol3);

				PdfPCell celCol4 = new PdfPCell(new Phrase("$  " + sTotInversiones.ToString("###,##0.00"), letraColateral));
				celCol4.BorderColor = iTextSharp.text.BaseColor.BLACK;
				//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
				celCol4.HorizontalAlignment = Element.ALIGN_RIGHT;
			celCol4.Colspan = 1;
			tColateral.AddCell(celCol4);

				

				PdfPCell celCol6 = new PdfPCell(new Phrase(" ", letraColateral));
			celCol6.Border = Rectangle.NO_BORDER;
			//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
			celCol6.HorizontalAlignment = Element.ALIGN_RIGHT;
			celCol6.Colspan = 3;
			tColateral.AddCell(celCol6);

				PdfPCell celCol7 = new PdfPCell(new Phrase("VEHICULO : ", letraColateralX));
			celCol7.Border = Rectangle.NO_BORDER;
			celCol7.HorizontalAlignment = Element.ALIGN_RIGHT;
				tColateral.AddCell(celCol7);

				PdfPCell celCol8 = new PdfPCell(new Phrase("$ " + sTotVehiculo.ToString("###,##0.00"), letraColateral));
				celCol8.BorderColor = iTextSharp.text.BaseColor.BLACK;
				//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
				celCol8.HorizontalAlignment = Element.ALIGN_RIGHT;
				tColateral.AddCell(celCol8);

				PdfPCell celCol9 = new PdfPCell(new Phrase("OTRO: ", letraColateralX));
			celCol9.Border = Rectangle.NO_BORDER;
			celCol9.HorizontalAlignment = Element.ALIGN_RIGHT;
				tColateral.AddCell(celCol9);

				PdfPCell celCol10 = new PdfPCell(new Phrase(" ", letraColateral));
				celCol10.BorderColor = iTextSharp.text.BaseColor.BLACK;
				//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
				celCol10.HorizontalAlignment = Element.ALIGN_RIGHT;
				tColateral.AddCell(celCol10);

				PdfPCell celCol11 = new PdfPCell(new Phrase(" ", letraColateral));
			celCol11.Border = Rectangle.NO_BORDER;
			
				celCol11.HorizontalAlignment = Element.ALIGN_CENTER;
			celCol11.Colspan = 3;
				tColateral.AddCell(celCol11);

				/*PdfPCell celCol12 = new PdfPCell(new Phrase(" ", letraColateral));
			celCol12.Border = Rectangle.NO_BORDER;
			//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
			celCol12.HorizontalAlignment = Element.ALIGN_RIGHT;
			celCol12.Colspan = 1;
				tColateral.AddCell(celCol12);*/

				

				if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
				{

					PdfPCell celColG = new PdfPCell(new Phrase("COLATERAL GARANTE", letraColateral));
					celColG.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG.BackgroundColor = new BaseColor(226, 239, 218);
					celColG.HorizontalAlignment = Element.ALIGN_CENTER;
					celColG.VerticalAlignment = Element.ALIGN_CENTER;
					celColG.Rowspan = 3;
					tColateral.AddCell(celColG);

					PdfPCell celColG1 = new PdfPCell(new Phrase("CASA : ", letraColateral));
					celColG1.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG1.BackgroundColor = new BaseColor(226, 239, 218);
					celColG1.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG1);

					PdfPCell celColG2 = new PdfPCell(new Phrase("$  " + sTotCasaG.ToString("###,##0.00"), letraColateral));
					celColG2.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG2.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG2);

					PdfPCell celColG3 = new PdfPCell(new Phrase("OTRO: ", letraColateral));
					celColG3.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG3.BackgroundColor = new BaseColor(226, 239, 218);
					celColG3.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG3);

					PdfPCell celColG4 = new PdfPCell(new Phrase("$  " + sTotInversionesG.ToString("###,##0.00"), letraColateral));
					celColG4.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG4.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG4);

					PdfPCell celColG5 = new PdfPCell(new Phrase(" ", letraColateral));
					celColG5.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG5.BackgroundColor = new BaseColor(226, 239, 218);
					celColG5.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG5);

					PdfPCell celColG6 = new PdfPCell(new Phrase(" ", letraColateral));
					celColG6.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG6.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG6);

					PdfPCell celColG7 = new PdfPCell(new Phrase("VEHICULO : ", letraColateral));
					celColG7.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG7.BackgroundColor = new BaseColor(226, 239, 218);
					celColG7.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG7);

					PdfPCell celColG8 = new PdfPCell(new Phrase("$  " + sTotVehiculoG.ToString("###,##0.00"), letraColateral));
					celColG8.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG8.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG8);

					PdfPCell celColG9 = new PdfPCell(new Phrase("OTRO: ", letraColateral));
					celColG9.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG9.BackgroundColor = new BaseColor(226, 239, 218);
					celColG9.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG9);

					PdfPCell celColG10 = new PdfPCell(new Phrase(" ", letraColateral));
					celColG10.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG10.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG10);

					PdfPCell celColG11 = new PdfPCell(new Phrase(" ", letraColateral));
					celColG11.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG11.BackgroundColor = new BaseColor(226, 239, 218);
					celColG11.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG11);

					PdfPCell celColG12 = new PdfPCell(new Phrase(" ", letraColateral));
					celColG12.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG12.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG12);

					PdfPCell celColG7a = new PdfPCell(new Phrase("TERRENO : ", letraColateral));
					celColG7a.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG7a.BackgroundColor = new BaseColor(226, 239, 218);
					celColG7a.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG7a);

					PdfPCell celColG8a = new PdfPCell(new Phrase("$  " + sTotTerrenoG.ToString("###,##0.00"), letraColateral));
					celColG8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG8a.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG8a);

					PdfPCell celColG9a = new PdfPCell(new Phrase("OTRO: ", letraColateral));
					celColG9a.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG9a.BackgroundColor = new BaseColor(226, 239, 218);
					celColG9a.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG9a);

					PdfPCell celColG10a = new PdfPCell(new Phrase(" ", letraColateral));
					celColG10a.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG10a.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG10a);

					PdfPCell celColG11a = new PdfPCell(new Phrase(" ", letraColateral));
					celColG11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celColG11a.BackgroundColor = new BaseColor(226, 239, 218);
					celColG11a.HorizontalAlignment = Element.ALIGN_CENTER;
					tColateral.AddCell(celColG11a);
				/*
					PdfPCell celColG12a = new PdfPCell(new Phrase(" ", letraColateral));
					celColG12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCol2.BackgroundColor = new BaseColor(226, 239, 218);
					celColG12a.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celColG12a);*/

				}


			

			PdfPCell celdAux619 = new PdfPCell(new Phrase("\n", letraColateral));
			celdAux619.Border = Rectangle.NO_BORDER;
			celdAux619.HorizontalAlignment = Element.ALIGN_CENTER;
			celdAux619.Colspan = 7;
			tColateral.AddCell(celdAux619);

			


			//Doc.NewPage();
			PdfPTable tColateral1 = new PdfPTable(7);
			tColateral1.WidthPercentage = 100;
			tColateral1.TotalWidth = page.Width - 90;
			tColateral1.HorizontalAlignment = 0;
			float[] widthstColateral1 = new float[] { .14f, .1f, .1f, .1f, .1f, .1f, .1f };
			tColateral1.SetWidths(widthstColateral1);


			Font TipoLetraSubTitulow = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

			PdfPCell celCarac0Ax = new PdfPCell(new Phrase("_______________________________________________________________________________________________________________", TipoLetraSubTitulow));
			celCarac0Ax.Border = Rectangle.NO_BORDER;
			celCarac0Ax.HorizontalAlignment = Element.ALIGN_CENTER;
			celCarac0Ax.Colspan = 7;
			tColateral1.AddCell(celCarac0Ax);

			//Doc.NewPage();

			PdfPCell celCarac0Ax1 = new PdfPCell(new Phrase("\n", TipoLetraSubTitulow));
			celCarac0Ax1.Border = Rectangle.NO_BORDER;
			celCarac0Ax.HorizontalAlignment = Element.ALIGN_CENTER;
			celCarac0Ax1.Colspan = 7;
			tColateral1.AddCell(celCarac0Ax1);

			//Doc.NewPage();


			PdfPCell celCap = new PdfPCell(new Phrase("              CAPACIDAD", letraColateralA));
			celCap.Border = Rectangle.NO_BORDER;
			//celCap.VerticalAlignment = Element.ALIGN_MIDDLE;
			celCap.VerticalAlignment = Element.ALIGN_LEFT;
			celCap.HorizontalAlignment = Element.ALIGN_LEFT;
			celCap.Rowspan = 4;
			celCap.Colspan = 1;
				tColateral1.AddCell(celCap);

			//Doc.NewPage();

			PdfPCell celCap1 = new PdfPCell(new Phrase("TITULAR", letraColateralA));
			
			celCap1.Colspan = 3;
				celCap1.HorizontalAlignment = Element.ALIGN_CENTER;
				tColateral1.AddCell(celCap1);

				if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
				{
					PdfPCell celCap2 = new PdfPCell(new Phrase("GARANTE", letraColateral));
					
					celCap2.HorizontalAlignment = Element.ALIGN_CENTER;
					celCap2.Colspan = 3;
					tColateral1.AddCell(celCap2);
				}
				else
				{
					PdfPCell celCap2 = new PdfPCell(new Phrase(" ", letraColateral));
					
					celCap2.HorizontalAlignment = Element.ALIGN_CENTER;
					celCap2.Colspan = 3;
					tColateral1.AddCell(celCap2);
				}

			/*PdfPCell celCap4x = new PdfPCell(new Phrase("", letraColateral));
			celCap4x.Border = Rectangle.NO_BORDER;
			celCap4x.HorizontalAlignment = Element.ALIGN_RIGHT;
			//celCap4.Colspan = 2;
			tColateral.AddCell(celCap4x);*/

			PdfPCell celCap4 = new PdfPCell(new Phrase("Ingresos:", letraColateralA));
			celCap4.Border = Rectangle.NO_BORDER;
			celCap4.HorizontalAlignment = Element.ALIGN_RIGHT;
			//celCap4.Colspan = 2;
				tColateral1.AddCell(celCap4);

				for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
				{
					dIngresos = dIngresos + Convert.ToDecimal(dtFluFin.Tables[2].Rows[0]["VALOR"].ToString());
				}

				decimal IngresoXPeriodicidad = dIngresos * sValorPeriodicidadTit;
				PdfPCell celCap5 = new PdfPCell(new Phrase(Convert.ToDecimal(IngresoXPeriodicidad).ToString("###,##0.00"), letraColateral));
				celCap5.BorderColor = iTextSharp.text.BaseColor.BLACK;
				//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
				celCap5.HorizontalAlignment = Element.ALIGN_RIGHT;
			celCap5.Colspan = 2;
			tColateral1.AddCell(celCap5);

				decimal IngresoXPeriodicidadGar = 0;

				if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
				{
					PdfPCell celCap6 = new PdfPCell(new Phrase("Ingresos:", letraColateral));
				celCap6.Border = Rectangle.NO_BORDER;
				celCap6.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral1.AddCell(celCap6);
				celCap5.Colspan = 2;

				//IngresoXPeriodicidadGar = Convert.ToDecimal(sTotalIngresos1) * sValorPeriodicidadTit;
				PdfPCell celCap7 = new PdfPCell(new Phrase("$  " /*+ Convert.ToDecimal(IngresoXPeriodicidadGar).ToString("###,##0.00")*/, letraColateral));
					celCap7.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
					celCap7.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral1.AddCell(celCap7);
				}
				else
				{
					PdfPCell celCap6 = new PdfPCell(new Phrase(" ", letraColateral));
					
					celCap6.HorizontalAlignment = Element.ALIGN_RIGHT;
				celCap6.Colspan = 2;
				tColateral1.AddCell(celCap6);
			

			/*	PdfPCell celCap7 = new PdfPCell(new Phrase(" ", letraColateral));
					celCap7.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
					celCap7.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celCap7);*/
				}

				decimal dDsiponibleTit = 0;
				string dPorcentajeTit = "", IngresosTit = "";
				decimal sValorCuotaCapacidadTit = 0;
				//IngresosTit = sIngresos;

				//IngresosTit = Convert.ToDecimal(Convert.ToDecimal(IngresoXPeriodicidad) - dPensionesAlimenticiasTitular).ToString();
				decimal dDsiponible1 = (dIngresos - sCompromisoCentralTit) / 2;
				sValorCuotaCapacidadTit = Convert.ToDecimal(dDsiponible1) - Convert.ToDecimal(sValorTitular);

				sCompromisoCentralTit = sCompromisoCentralTit * sValorPeriodicidadTit;


				if (sValorCuotaCapacidadTit > 0)
				{
					PdfPCell celCap8 = new PdfPCell(new Phrase(/*"    TITULAR : " + sValorCuotaCapacidadTit*/"", letraColateral));
				
					celCap8.HorizontalAlignment = Element.ALIGN_LEFT;
					celCap8.Colspan = 2;
					tColateral1.AddCell(celCap8);
				}
				else
				{
					PdfPCell celCap8 = new PdfPCell(new Phrase("    TITULAR : " + sValorCuotaCapacidadTit, letraColateralRojo));
					celCap8.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celCap8.BackgroundColor = new BaseColor(226, 239, 218);
					celCap8.HorizontalAlignment = Element.ALIGN_LEFT;
					celCap8.Colspan = 2;
					tColateral1.AddCell(celCap8);

				}

				//--COMPROMISO CENTRAL
				PdfPCell celCap9 = new PdfPCell(new Phrase("Compromiso Central:", letraColateralA));
			celCap9.Border = Rectangle.NO_BORDER;
			celCap9.HorizontalAlignment = Element.ALIGN_RIGHT;
				tColateral1.AddCell(celCap9);

				if (dtFluFin.Tables[3].Rows.Count != 0)
				{
					//sCompromisoCentralTit = sCompromisoCentralTit * sValorPeriodicidadTit;
					//PdfPCell celCap10 = new PdfPCell(new Phrase(dsEquifax1.Tables[0].Rows[0]["comp_central_titular"].ToString(), letraColateral));
					PdfPCell celCap10 = new PdfPCell(new Phrase(Convert.ToDecimal(sCompromisoCentralTit).ToString("###,##0.00"), letraColateral));
					celCap10.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
					celCap10.HorizontalAlignment = Element.ALIGN_RIGHT;
				celCap10.Colspan = 2;
				tColateral1.AddCell(celCap10);
				}
				else
				{

					PdfPCell celCap10 = new PdfPCell(new Phrase("0", letraColateral));
					celCap10.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
					celCap10.HorizontalAlignment = Element.ALIGN_RIGHT;
				celCap10.Colspan = 2;
				tColateral1.AddCell(celCap10);
				}

				if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
				{
					if (sCompromisoCentralGar > 0)
					{

						PdfPCell celCap11 = new PdfPCell(new Phrase("Compromiso Central:", letraColateral));
					celCap11.Border = Rectangle.NO_BORDER;
					celCap11.HorizontalAlignment = Element.ALIGN_RIGHT;
						tColateral1.AddCell(celCap11);
						sCompromisoCentralGar = sCompromisoCentralGar * sValorPeriodicidadTit;
						//PdfPCell celCap12 = new PdfPCell(new Phrase(dsEquifax1.Tables[0].Rows[0]["comp_central_garante"].ToString(), letraColateral));
						PdfPCell celCap12 = new PdfPCell(new Phrase(Convert.ToDecimal(sCompromisoCentralGar).ToString("###,##0.00"), letraColateral));
						celCap12.BorderColor = iTextSharp.text.BaseColor.BLACK;
						//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
						celCap12.HorizontalAlignment = Element.ALIGN_RIGHT;
						tColateral1.AddCell(celCap12);
					}
					else
					{
						PdfPCell celCap11 = new PdfPCell(new Phrase("Compromiso Central:", letraColateral));
					celCap11.Border = Rectangle.NO_BORDER;
					celCap11.HorizontalAlignment = Element.ALIGN_RIGHT;
						tColateral1.AddCell(celCap11);

						PdfPCell celCap12 = new PdfPCell(new Phrase("0.00", letraColateral));
						celCap12.BorderColor = iTextSharp.text.BaseColor.BLACK;
						//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
						celCap12.HorizontalAlignment = Element.ALIGN_RIGHT;
						tColateral1.AddCell(celCap12);
					}
				}
				else
				{
					PdfPCell celCap11 = new PdfPCell(new Phrase(" ", letraColateral));
				celCap11.Colspan = 2;
				celCap11.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral1.AddCell(celCap11);

					/*PdfPCell celCap12 = new PdfPCell(new Phrase(" ", letraColateral));
					celCap12.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
					celCap12.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celCap12);*/
				}

				if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
				{
					decimal dDsiponible2 = (Convert.ToDecimal(IngresoXPeriodicidadGar) - sCompromisoCentralGar) / 2;
					decimal sValorCuotaCapacidadGar = Convert.ToDecimal(dDsiponible2) - Convert.ToDecimal(sValorTitular);


					if (sValorCuotaCapacidadGar > 0)
					{
						PdfPCell celCap13 = new PdfPCell(new Phrase("     GARANTE : " + decimal.Round(Convert.ToDecimal(sValorCuotaCapacidadGar.ToString()), 2), letraColateral));
						
						celCap13.HorizontalAlignment = Element.ALIGN_LEFT;
						celCap13.Colspan = 2;
						tColateral1.AddCell(celCap13);

					}
					else
					{
						PdfPCell celCap13 = new PdfPCell(new Phrase("     GARANTE : " + decimal.Round(Convert.ToDecimal(sValorCuotaCapacidadGar.ToString()), 2), letraColateralRojo));
						
						celCap13.HorizontalAlignment = Element.ALIGN_LEFT;
						celCap13.Colspan = 2;
						tColateral1.AddCell(celCap13);

					}
				}
				else
				{
					PdfPCell celCap13 = new PdfPCell(new Phrase(" ", letraColateralRojo));
					
					celCap13.HorizontalAlignment = Element.ALIGN_LEFT;
				//celCap13.Colspan = 2;
				celCap13.Colspan = 2;
				tColateral1.AddCell(celCap13);

					
				}

				//----DISPONIBLE TITULAR---

				PdfPCell celCap14 = new PdfPCell(new Phrase("Disponible:", letraColateralA));
			celCap14.Border = Rectangle.NO_BORDER;
			celCap14.HorizontalAlignment = Element.ALIGN_RIGHT;
			celCap14.Colspan=1;
				tColateral1.AddCell(celCap14);

				decimal dDsiponible = 0, dCompCentral = 0;
				string dPorcentaje = "";
				string dPorcentajeG = "";

				sIngresos = Convert.ToDecimal(Convert.ToDecimal(IngresoXPeriodicidad) - dPensionesAlimenticiasTitular).ToString();



				//dDsiponible = (Convert.ToDecimal(IngresoXPeriodicidad) - sCompromisoCentralTit) / 2;

				PdfPCell celCap15 = new PdfPCell(new Phrase("$  " + dDsiponible.ToString("###,##0.00"), letraColateral));
				celCap15.BorderColor = iTextSharp.text.BaseColor.BLACK;
				//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
				celCap15.HorizontalAlignment = Element.ALIGN_RIGHT;
			celCap15.Colspan = 2;
			tColateral1.AddCell(celCap15);
				//---------------

				if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
				{
					decimal dDsiponibleG = 0, dCompCentralG = 0;
					//if (dsEquifax1.Tables[0].Rows.Count != 0)
					//{
					//    dCompCentralG = Convert.ToDecimal(dsEquifax1.Tables[0].Rows[0]["comp_central_garante"].ToString());
					//}

					//dDsiponibleG = (Convert.ToDecimal(IngresoXPeriodicidadGar) - sCompromisoCentralGar) / 2;

					PdfPCell celCap16 = new PdfPCell(new Phrase("Disponible:", letraColateralA));
				celCap16.Border = Rectangle.NO_BORDER;
				celCap16.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral1.AddCell(celCap16);

					//if (sCodSectorGar == "A01" || sCodSectorGar == "A02" || sCodSectorGar == "A03")//--Solo micro y ganaderia 80% actividad economica socios garantes
					//{
					//    dPorcentajeG = Convert.ToDecimal(0.8).ToString();
					//    dDsiponibleG = (Convert.ToDecimal(IngresoXPeriodicidadGar) - sCompromisoCentralGar) * Convert.ToDecimal(dPorcentajeG);
					//}
					//else//--60%
					//{
					//    dPorcentajeG = Convert.ToDecimal(0.6).ToString();
					//    dDsiponibleG = (Convert.ToDecimal(IngresoXPeriodicidadGar) - sCompromisoCentralGar) * Convert.ToDecimal(dPorcentajeG);
					//}

					PdfPCell celCap17 = new PdfPCell(new Phrase("$  " + dDsiponibleG.ToString("###,##0.00"), letraColateral));
					celCap17.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
					celCap17.HorizontalAlignment = Element.ALIGN_RIGHT;
				celCap17.Colspan = 2;
				tColateral1.AddCell(celCap17);

				}
				else
				{
					PdfPCell celCap16 = new PdfPCell(new Phrase(" ", letraColateral));
				celCap16.Colspan = 2;
				celCap16.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral1.AddCell(celCap16);

					/*PdfPCell celCap17 = new PdfPCell(new Phrase(" ", letraColateral));
					celCap17.BorderColor = iTextSharp.text.BaseColor.BLACK;
					//celCap5.BackgroundColor = new BaseColor(226, 239, 218);
					celCap17.HorizontalAlignment = Element.ALIGN_RIGHT;
					tColateral.AddCell(celCap17);*/
				}

				PdfPCell celCap18 = new PdfPCell(new Phrase("  ", letraColateral));
				
				celCap18.HorizontalAlignment = Element.ALIGN_CENTER;
				celCap18.Colspan = 2;
				tColateral1.AddCell(celCap18);

				PdfPCell celCond = new PdfPCell(new Phrase("\nCONDICIONES ", letraColateralA));
			celCond.Border = Rectangle.NO_BORDER;
			celCond.HorizontalAlignment = Element.ALIGN_CENTER;
				celCond.Rowspan = 2;
				tColateral1.AddCell(celCond);


				PdfPCell celCond1 = new PdfPCell(new Phrase("\n\n\n  ", letraColateral));
				celCond1.BorderColor = iTextSharp.text.BaseColor.BLACK;
				celCond1.HorizontalAlignment = Element.ALIGN_CENTER;
				celCond1.Colspan = 6;
				tColateral1.AddCell(celCond1);






			PdfPCell celd84X = new PdfPCell(new Phrase("\n\n\n\n", letraColateral));
			celd84X.Border = Rectangle.NO_BORDER;
			celd84X.BorderColor = BaseColor.WHITE;
			celd84X.HorizontalAlignment = Element.ALIGN_LEFT;
			//celd84X.Colspan = 2;
			tColateral1.AddCell(celd84X);





			/*PdfPCell celdCond1 = new PdfPCell(new Phrase("CONDICIONES: ", letraColateral));
			celdCond1.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdCond1.BackgroundColor = new BaseColor(198, 224, 180);
			//  celdCond1.HorizontalAlignment = Element.ALIGN_LEFT;
			celdCond1.HorizontalAlignment = Element.ALIGN_MIDDLE;
			celdCond1.UseVariableBorders = true;
			celdCond1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
			celdCond1.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
			tColateral.AddCell(celdCond1);

			PdfPCell celdCond2 = new PdfPCell(new Phrase(txtObservaciones2.Text, letraColateral));
			celdCond2.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdCond2.HorizontalAlignment = Element.ALIGN_LEFT;
			celdCond2.UseVariableBorders = true;
			celdCond2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
			celdCond2.Colspan = 6;
			tColateral.AddCell(celdCond2);*/

			PdfPCell celdaColateral = new PdfPCell((tColateral));
				celdaColateral.BorderColor = iTextSharp.text.BaseColor.BLACK;
				celdaColateral.UseVariableBorders = true;
				celdaColateral.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
				celdaColateral.BorderWidth = 0;


			PdfPCell celdaColateral1 = new PdfPCell((tColateral1));
			celdaColateral1.BorderColor = iTextSharp.text.BaseColor.BLACK;
			celdaColateral1.UseVariableBorders = true;
			celdaColateral1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
			celdaColateral1.BorderWidth = 0;


			tCuadroColateral.AddCell(celdaColateral);
				Doc.Add(tCuadroColateral);

			tCuadroColateral2.AddCell(celdaColateral1);
			Doc.Add(tCuadroColateral2);
			/// *********************** FIN COLATERAL - CAPACIDAD  *********************************

			if (dtFluFin.Tables[4].Rows.Count != 0 || dtFluFin.Tables[5].Rows.Count != 0 || dtFluFin.Tables[2].Rows.Count != 0 || dtFluFin.Tables[3].Rows.Count != 0)
				{
					try
					{
						PdfPTable tActPasTitular = new PdfPTable(4);
						tActPasTitular.WidthPercentage = 100;
						tActPasTitular.HorizontalAlignment = 0;
						float[] widthstActPasTitular = new float[] { .3f, .3f, .3f, .3f };
						tActPasTitular.SetWidths(widthstActPasTitular);

						PdfPTable tCuadrofinf = new PdfPTable(1);
						tCuadrofinf.WidthPercentage = 100;
						tCuadrofinf.HorizontalAlignment = 0;
						float[] widthstCuadrofinf = new float[] { .5f };
						tCuadrofinf.SetWidths(widthstCuadrofinf);

						PdfPTable tCuadrofinf1 = new PdfPTable(1);
						tCuadrofinf1.WidthPercentage = 100;
						tCuadrofinf1.HorizontalAlignment = 0;
						float[] widthstCuadrofinf1 = new float[] { .5f };
						tCuadrofinf1.SetWidths(widthstCuadrofinf);

						PdfPTable tfinf = new PdfPTable(2);
						tfinf.WidthPercentage = 17;
						tfinf.HorizontalAlignment = 0;
						float[] widths = new float[] { .2f, .135f };
						tfinf.SetWidths(widths);

						PdfPTable tfinf1 = new PdfPTable(2);
						tfinf1.WidthPercentage = 17;
						tfinf1.HorizontalAlignment = 1;
						float[] widths1 = new float[] { .2f, .135f };
						tfinf1.SetWidths(widths1);

						PdfPTable tfinf2 = new PdfPTable(2);
						tfinf2.WidthPercentage = 100;
						tfinf2.TotalWidth = page.Width - 20;
						tfinf2.HorizontalAlignment = 0;
						float[] widths2 = new float[] { .3f, .135f };
						tfinf2.SetWidths(widths2);

						PdfPTable tfinf3 = new PdfPTable(2);
						tfinf3.WidthPercentage = 100;
						tfinf3.TotalWidth = page.Width - 20;
						//tfinf3.LockedWidth = true;
						tfinf3.HorizontalAlignment = 1;
						float[] widths3 = new float[] { .3f, .1f };
						tfinf3.SetWidths(widths3);

						PdfPTable tfinf4 = new PdfPTable(2);
						tfinf4.WidthPercentage = 100;
						tfinf4.TotalWidth = page.Width - 90;
						//tfinf3.LockedWidth = true;
						tfinf4.HorizontalAlignment = 0;
						float[] widths4 = new float[] { .2f, .2f };
						tfinf4.SetWidths(widths4);
						//tfinf4.SpacingAfter = 20f;


						PdfPTable tfinf4a = new PdfPTable(1);
						tfinf4a.WidthPercentage = 100;
						tfinf4a.TotalWidth = page.Width - 330;
						//tfinf3.LockedWidth = true;
						tfinf4a.HorizontalAlignment = 1;
						float[] widths4a = new float[] { .2f };
						tfinf4a.SetWidths(widths4a);
						//tfinf4a.SpacingAfter = 20f;

						PdfPTable tfinf6 = new PdfPTable(6);
						tfinf6.WidthPercentage = 100;
						tfinf6.TotalWidth = page.Width - 90;
						tfinf6.HorizontalAlignment = 0;
						float[] widths6 = new float[] { .1f, .3f, .2f, .1f ,.3f, .2f };
						tfinf6.SetWidths(widths6);
						//tfinf6.SpacingAfter = 20f;


						PdfPTable tfinf7 = new PdfPTable(2);
						tfinf7.WidthPercentage = 100;
						tfinf7.TotalWidth = page.Width - 90;
						tfinf7.HorizontalAlignment = 0;
						float[] widths7 = new float[] { .3f, .3f };
						tfinf7.SetWidths(widths7);
						//tfinf7.SpacingBefore = 40f;
						//tfinf7.SpacingAfter = 20f;


						PdfPTable tfinf8 = new PdfPTable(4);
						tfinf8.WidthPercentage = 100;
						//tfinf8.TotalWidth = page.Width - 90;
						tfinf8.HorizontalAlignment = 0;
						float[] widths8 = new float[] { .3f, .3f, .3f, .3f };
						tfinf8.SetWidths(widths8);
						//tfinf8.SpacingAfter = 20f;

						PdfPTable tfinf9 = new PdfPTable(2);
						tfinf9.WidthPercentage = 100;
						tfinf9.TotalWidth = page.Width - 90;
						tfinf9.HorizontalAlignment = 0;
						float[] widths9 = new float[] { .3f, .3f };
						tfinf9.SetWidths(widths9);
						// tfinf9.SpacingAfter = 20f;

						PdfPTable tInfTec6 = new PdfPTable(2);
						tInfTec6.WidthPercentage = 100;
						tInfTec6.HorizontalAlignment = 0;
						float[] widthstInfTec6 = new float[] { .4f, .1f };
						tInfTec6.SetWidths(widthstInfTec6);


						Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD, BaseColor.WHITE);
						Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
						Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL, BaseColor.BLACK);
						Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL);
						Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 6, Font.BOLD);
						Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD);
						Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
					Font TipoLetraTituloA = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);


					if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
						{

							PdfPCell celd84 = new PdfPCell(new Phrase("\nCapital", TipoLetraTituloA));
						celd84.Border = Rectangle.NO_BORDER;
						celd84.HorizontalAlignment = Element.ALIGN_LEFT;
							
							//celd84.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
							tInfTec6.AddCell(celd84);

							PdfPCell celd85 = new PdfPCell(new Phrase("FLUJO DE INFORMACIÓN FINANCIERA GARANTE", TipoLetraTitulo));
							celd85.BorderColor = new BaseColor(36, 113, 163);
							celd85.BackgroundColor = new BaseColor(36, 113, 163);
							celd85.HorizontalAlignment = Element.ALIGN_CENTER;
							celd85.UseVariableBorders = true;

							tInfTec6.AddCell(celd85);
						}
						else
						{

						PdfPCell celd84 = new PdfPCell(new Phrase("\nCapital", TipoLetraTituloA));
					
						
						celd84.HorizontalAlignment = Element.ALIGN_LEFT;
							celd84.Colspan = 2;
						celd84.Border = Rectangle.NO_BORDER;
						tInfTec6.AddCell(celd84);
						}
						decimal dFtActivos = 0, dFtPasivos = 0, dFtPatrimonio = 0;

						//string Mensaje;

						decimal dFtIngresos = 0, dFtEgresos = 0;

						for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
						{
							dFtIngresos = dFtIngresos + Convert.ToDecimal(dtFluFin.Tables[2].Rows[i]["VALOR"].ToString());
						}
						for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
						{
							dFtEgresos = dFtEgresos + Convert.ToDecimal(dtFluFin.Tables[3].Rows[i]["VALOR"].ToString());
						}
						for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
						{
							dFtActivos = dFtActivos + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
						}
						for (int p = 0; p < dtFluFin.Tables[5].Rows.Count; p++)
						{
							dFtPasivos = dFtPasivos + Convert.ToDecimal(dtFluFin.Tables[5].Rows[p]["VALOR"].ToString());
						}

						dFtPatrimonio = dFtActivos - dFtPasivos;

						decimal dPasivoPatrimonio = dFtPasivos + dFtPatrimonio;
						decimal sIngresosEgresos = dFtIngresos - dFtEgresos;

						for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
						{
							PdfPCell celdActivo1 = new PdfPCell(new Phrase(dtFluFin.Tables[4].Rows[i]["DESCRIPCION"].ToString(), letravalor));
							celdActivo1.UseVariableBorders = true;
							celdActivo1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
							tfinf.AddCell(celdActivo1);

							PdfPCell celdActivo2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["valor"].ToString()).ToString("###,##0.00"), letravalor)); //fila[2].ToString()
							celdActivo2.UseVariableBorders = true;
							celdActivo2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
							celdActivo2.HorizontalAlignment = Element.ALIGN_RIGHT;
							tfinf.AddCell(celdActivo2);
						}

						for (int x = 0; x < dtFluFin.Tables[5].Rows.Count; x++)
						{
							PdfPCell celdPasivo1 = new PdfPCell(new Phrase(dtFluFin.Tables[5].Rows[x]["DESCRIPCION"].ToString(), letravalor)); //fila[1].ToString()
							celdPasivo1.UseVariableBorders = true;
							celdPasivo1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
							tfinf1.AddCell(celdPasivo1);

							PdfPCell celdPasivo2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFin.Tables[5].Rows[x]["valor"].ToString()).ToString("###,##0.00"), letravalor)); //fila[2].ToString()
							celdPasivo2.UseVariableBorders = true;
							celdPasivo2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
							celdPasivo2.HorizontalAlignment = Element.ALIGN_RIGHT;
							tfinf1.AddCell(celdPasivo2);

						}

						if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
						{
							PdfPCell cell = new PdfPCell(new Phrase("ACTIVOX", letraTabla));
							cell.UseVariableBorders = true;
							cell.BackgroundColor = new BaseColor(198, 224, 180);
						cell.Colspan = 2;
							tfinf6.AddCell(cell);

							PdfPCell cell1 = new PdfPCell(new Phrase("PASIVOX", letraTabla));
							cell1.UseVariableBorders = true;
						
							tfinf6.AddCell(cell1);

							PdfPCell cell2 = new PdfPCell(new Phrase("ACTIVOY", letraTabla));
							cell2.UseVariableBorders = true;
							cell2.BackgroundColor = new BaseColor(198, 224, 180);
							tfinf6.AddCell(cell2);

							PdfPCell cell3 = new PdfPCell(new Phrase("VALOR", letraTabla));
							cell3.UseVariableBorders = true;
							
							tfinf6.AddCell(cell3);
						}
						else
						{


						

						PdfPCell celColU = new PdfPCell(new Phrase("TITULAR", letraColateralA));
						celColU.Border = Rectangle.NO_BORDER;

						celColU.HorizontalAlignment = Element.ALIGN_CENTER;
						//celColU.VerticalAlignment = Element.ALIGN_CENTER;
						celColU.Rowspan = 5;
						celColU.Colspan = 1;
						tfinf6.AddCell(celColU);
						PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letraTabla));
							cell.UseVariableBorders = true;
					
							cell.Colspan = 1;
							tfinf6.AddCell(cell);



						PdfPCell cell11 = new PdfPCell(new Phrase("ACTIVO", letraTabla));
						cell11.UseVariableBorders = true;
						tfinf6.AddCell(cell11);

						PdfPCell celColU2 = new PdfPCell(new Phrase("GARANTE", letraColateralA));
						celColU2.Border = Rectangle.NO_BORDER;

						celColU2.HorizontalAlignment = Element.ALIGN_CENTER;
						celColU2.VerticalAlignment = Element.ALIGN_CENTER;
						celColU2.Rowspan = 3;
						celColU2.Colspan = 1;
						tfinf6.AddCell(celColU2);

						cell11 = new PdfPCell(new Phrase("PASIVO", letraTabla));
						cell11.Colspan = 1;
						tfinf6.AddCell(cell11);
						PdfPCell cell1 = new PdfPCell(new Phrase("VALOR", letraTabla));
							cell1.UseVariableBorders = true;
						
							cell1.Colspan = 1;
							tfinf6.AddCell(cell1);

						}

						if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
						{
							PdfPCell cellTotA = new PdfPCell(new Paragraph("           TOTAL ACTIVOS                                     " + Convert.ToDecimal(dFtActivos).ToString("###,##0.00"), letravalorTot));
						//cellTotA.BorderColor = new BaseColor(226, 239, 218);
						cellTotA.BackgroundColor = new BaseColor(226, 239, 218);
						cellTotA.UseVariableBorders = true;
							cellTotA.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
							cellTotA.HorizontalAlignment = Element.ALIGN_RIGHT;
							cellTotA.BorderWidth = 2;
							tfinf8.AddCell(cellTotA);

							PdfPCell cellTotP = new PdfPCell(new Paragraph("            TOTAL PASIVOS                                    " + Convert.ToDecimal(dFtPasivos).ToString("###,##0.00"), letravalorTot));
						//cellTotP.Border = Rectangle.NO_BORDER;
						cellTotP.UseVariableBorders = true;
							cellTotP.BorderColorRight = new BaseColor(226, 239, 218);
							cellTotA.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
							cellTotP.HorizontalAlignment = Element.ALIGN_RIGHT;
							cellTotP.BorderWidth = 1;
							tfinf8.AddCell(cellTotP);

						}
						else
						{
							PdfPCell cellTotA = new PdfPCell(new Paragraph("     TOTAL ACTIVOS                                     " + Convert.ToDecimal(dFtActivos).ToString("###,##0.00"), letravalorTot));
							cellTotA.BorderColor = new BaseColor(226, 239, 218);
						cellTotA.Border = Rectangle.NO_BORDER;



						cellTotA.UseVariableBorders = true;
							cellTotA.HorizontalAlignment = Element.ALIGN_CENTER;
							cellTotA.Colspan = 2;
							//cellTotA.BorderColorLeft = new BaseColor(226, 239, 218);
							cellTotA.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
							cellTotA.BorderWidth = 1;
							tfinf8.AddCell(cellTotA);


						/*PdfPCell cellTotP = new PdfPCell(new Paragraph("", letravalorTot));
						cellTotP.UseVariableBorders = true;
						cellTotP.HorizontalAlignment = Element.ALIGN_RIGHT;
						cellTotP.Colspan = 1;
						
						cellTotA.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
						//cellTotP.BorderWidth = 1;
						tfinf8.AddCell(cellTotP);*/





						PdfPCell cellTotP1 = new PdfPCell(new Paragraph("     TOTAL PASIVOS                                    " + Convert.ToDecimal(dFtPasivos).ToString("###,##0.00"), letravalorTot));
							//cellTotP.BorderColor = new BaseColor(226, 239, 218);
						//cellTotP.Border = Rectangle.NO_BORDER;


						cellTotP1.UseVariableBorders = true;
							cellTotP1.HorizontalAlignment = Element.ALIGN_CENTER;
							cellTotP1.Colspan = 2;
							//cellTotP.BorderColorRight = new BaseColor(226, 239, 218);
							cellTotA.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
							//cellTotP.BorderWidth = 1;
							tfinf8.AddCell(cellTotP1);
						}

						if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
						{

							//PATRIMONIO PORCENTAJE
							decimal dPatrimonioPorcentaje = 0;
							if (Convert.ToDecimal(dFtPatrimonio) == 0 || Convert.ToDecimal(dFtActivos) == 0)
							{
								dFtPatrimonio = 0;
								dFtActivos = 0;
								dPatrimonioPorcentaje = 0;
							}
							else
							{
								dPatrimonioPorcentaje = (Convert.ToDecimal(dFtPatrimonio) * 100) / Convert.ToDecimal(dFtActivos);
							}

							PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos) A $ " + Convert.ToDecimal(dFtPatrimonio).ToString("###,##0.00") + "        " + Convert.ToDecimal(dPatrimonioPorcentaje).ToString("###,##0.00") + " %", letravalorPat));
							
							cellPat.UseVariableBorders = true;
							cellPat.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
						
						cellPat.BorderColorRight = iTextSharp.text.BaseColor.BLACK;

						cellPat.HorizontalAlignment = Element.ALIGN_RIGHT;
							cellPat.BorderWidth = 2;

							PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(dPasivoPatrimonio).ToString("###,##0.00"), letravalorPat));
							
							cellPasPat.UseVariableBorders = true;
							cellPasPat.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
							cellPasPat.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
							cellPasPat.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
							cellPasPat.HorizontalAlignment = Element.ALIGN_RIGHT;
							cellPasPat.BorderWidth = 2;

							tfinf4.AddCell(cellPat);
						}
						else
						{

							//PATRIMONIO PORCENTAJE
							decimal dPatrimonioPorcentaje = (dFtPasivos==0)?0:(Convert.ToDecimal(dFtPatrimonio) * 100) / Convert.ToDecimal(dFtPasivos);

							PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos) B $ " + Convert.ToDecimal(dFtPatrimonio).ToString("###,##0.00") + "        " + Convert.ToDecimal(dPatrimonioPorcentaje).ToString("###,##0.00") + " %", letravalorPat));
							
							cellPat.UseVariableBorders = true;
							cellPat.Colspan = 2;
							cellPat.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
							cellPat.BorderColorRight = new BaseColor(226, 239, 218);
							cellPat.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
							cellPat.BorderWidth = 1;

							tfinf4.AddCell(cellPat);
						}


						if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
						{
							PdfPCell celda = new PdfPCell((tfinf));
							celda.BorderColor = new BaseColor(226, 239, 218);
							celda.UseVariableBorders = true;
							celda.BorderColorLeft = new BaseColor(226, 239, 218);
							celda.HorizontalAlignment = Element.ALIGN_LEFT;
							tfinf6.AddCell(celda);

							PdfPCell celda1a = new PdfPCell((tfinf1));
							celda1a.BorderColor = new BaseColor(226, 239, 218);
							celda1a.HorizontalAlignment = Element.ALIGN_RIGHT;
							celda1a.UseVariableBorders = true;
							//celda1a.BorderWidth = 0;
							celda1a.BorderColorRight = new BaseColor(226, 239, 218);
							tfinf6.AddCell(celda1a);
						}

						////////////////////// INFORMACION FINANCIER GARANTE  ////////////////////////////

						if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
						{


							PdfPTable tfinf8G = new PdfPTable(2);
							tfinf8G.WidthPercentage = 50;
							tfinf8G.TotalWidth = page.Width - 90;
							tfinf8G.HorizontalAlignment = 0;
							float[] widths8G = new float[] { .3f, .3f };
							tfinf8G.SetWidths(widths8G);


							PdfPTable tInfoFinanGarante = new PdfPTable(4);
							tInfoFinanGarante.WidthPercentage = 100;
							tInfoFinanGarante.TotalWidth = page.Width - 90;
							tInfoFinanGarante.HorizontalAlignment = 0;
							float[] widthsInfoFinanGarante = new float[] { .1f, .1f, .1f, .1f };
							tInfoFinanGarante.SetWidths(widthsInfoFinanGarante);


							PdfPTable tInfoActivosGar = new PdfPTable(2);
							tInfoActivosGar.WidthPercentage = 50;
							tInfoActivosGar.TotalWidth = page.Width - 90;
							tInfoActivosGar.HorizontalAlignment = 0;
							float[] widthsActivosGar = new float[] { .2f, .1f };
							tInfoActivosGar.SetWidths(widthsActivosGar);

							PdfPTable tInfoPasivosGar = new PdfPTable(2);
							tInfoPasivosGar.WidthPercentage = 50;
							tInfoPasivosGar.TotalWidth = page.Width - 90;
							tInfoPasivosGar.HorizontalAlignment = 0;
							float[] widthsPasivosGar = new float[] { .2f, .1f };
							tInfoPasivosGar.SetWidths(widthsPasivosGar);


							Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
							Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

							for (int i = 0; i < dsGar1.Tables[0].Rows.Count; i++)
							{

								//string sCodSocioGarante = dsGar1.Tables[0].Rows[i]["codigo_socio_garante"].ToString();
								//string sCedGarante = dsGar1.Tables[0].Rows[i]["numero_id"].ToString(); ;

								PdfPCell celdG2 = new PdfPCell(new Phrase("ACTIVOS", TipoLetraSubTitulo));
								celdG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
								celdG2.BackgroundColor = new BaseColor(198, 224, 180);
								celdG2.HorizontalAlignment = Element.ALIGN_CENTER;
								celdG2.Colspan = 2;
								tInfoFinanGarante.AddCell(celdG2);

								PdfPCell celdG3 = new PdfPCell(new Phrase("PASIVOS", TipoLetraSubTitulo));
								celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
								celdG3.BackgroundColor = new BaseColor(198, 224, 180);
								celdG3.HorizontalAlignment = Element.ALIGN_CENTER;
								celdG3.Colspan = 2;
								tInfoFinanGarante.AddCell(celdG3);

								//*****ACTIVOS  
								for (int a = 0; a < dtFluFin.Tables[4].Rows.Count; a++)
								{
									PdfPCell celdA1 = new PdfPCell(new Phrase(dtFluFin.Tables[4].Rows[a]["DESCRIPCION"].ToString(), TipoLetraNormal));
									celdA1.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celdA1.HorizontalAlignment = Element.ALIGN_LEFT;
									tInfoActivosGar.AddCell(celdA1);

									PdfPCell celdA2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFin.Tables[4].Rows[a]["VALOR"].ToString()).ToString("###,##0.00"), TipoLetraNormal));
									celdA2.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celdA2.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfoActivosGar.AddCell(celdA2);
								}


								PdfPCell celda4 = new PdfPCell((tInfoActivosGar));
								celda4.BorderColor = iTextSharp.text.BaseColor.WHITE;
								celda4.HorizontalAlignment = Element.ALIGN_LEFT;
								celda4.Colspan = 3;
								celda4.PaddingRight = 10;
								celda4.PaddingLeft = 10f;
								celda4.PaddingTop = 10f;
								celda4.PaddingBottom = 10f;
								//  tInfoFinanGarante.AddCell(celda4);

								//*****PASIVOS
								for (int p = 0; p < dtFluFin.Tables[5].Rows.Count; p++)
								{
									PdfPCell celdP1 = new PdfPCell(new Phrase(dtFluFin.Tables[5].Rows[p]["DESCRIPCION"].ToString(), TipoLetraNormal));
									celdP1.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celdP1.HorizontalAlignment = Element.ALIGN_LEFT;
									tInfoPasivosGar.AddCell(celdP1);

									PdfPCell celdP2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFin.Tables[5].Rows[p]["VALOR"].ToString()).ToString("###,##0.00"), TipoLetraNormal));
									celdP2.BorderColor = iTextSharp.text.BaseColor.BLACK;
									celdP2.HorizontalAlignment = Element.ALIGN_RIGHT;
									tInfoPasivosGar.AddCell(celdP2);
								}

								PdfPCell celda5 = new PdfPCell((tInfoPasivosGar));
								celda5.BorderColor = iTextSharp.text.BaseColor.BLACK;

								celda5.HorizontalAlignment = Element.ALIGN_LEFT;
								celda5.PaddingRight = 1;
								celda5.Colspan = 2;
								celda5.PaddingLeft = 10f;
								celda5.PaddingTop = 10f;
								// tInfoFinanGarante.AddCell(celda5);

								//------------------------------

								//PdfPCell cellTotAG = new PdfPCell(new Paragraph("     TOTAL ACTIVOS    " + Convert.ToDecimal(sActivos).ToString("###,##0.00"), letravalorTot));
								//cellTotAG.BorderColor = iTextSharp.text.BaseColor.WHITE;
								//cellTotAG.BackgroundColor = new BaseColor(226, 239, 218);
								//cellTotAG.UseVariableBorders = true;
								//cellTotAG.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								//tfinf8.AddCell(cellTotAG);

								//PdfPCell cellTotPG = new PdfPCell(new Paragraph("     TOTAL PASIVOS    " + Convert.ToDecimal(sPasivos).ToString("###,##0.00"), letravalorTot));
								//cellTotPG.BorderColor = iTextSharp.text.BaseColor.WHITE;
								//cellTotPG.BackgroundColor = new BaseColor(226, 239, 218);
								//cellTotPG.UseVariableBorders = true;
								//cellTotPG.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
								//tfinf8.AddCell(cellTotPG);


								PdfPCell celd26 = new PdfPCell(new Phrase("TOTAL ACTIVOS                                     " + Convert.ToDecimal(/*sTotalActivos1*/"0").ToString("###,##0.00"), letravalorTot));
								celd26.UseVariableBorders = true;
							celd26.Border = Rectangle.NO_BORDER;


							celd26.BorderColor = new BaseColor(226, 239, 218);
							celd26.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celd26.HorizontalAlignment = Element.ALIGN_RIGHT;
								celd26.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
							//	celd26.BorderColorRight = new BaseColor(226, 239, 218);
							//	celd26.BorderColorBottom = new BaseColor(226, 239, 218);
							celd26.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celd26.HorizontalAlignment = Element.ALIGN_RIGHT;
							tfinf8.AddCell(celd26);

								//PdfPCell celd27 = new PdfPCell(new Phrase( sTotalActivos1, TipoLetraSubTitulo));
								//celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
								//celd27.BackgroundColor = new BaseColor(198, 224, 180);
								//celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
								//tInfoFinanGarante.AddCell(celd27);

								PdfPCell celd28 = new PdfPCell(new Phrase("TOTAL PASIVOS                                    " + Convert.ToDecimal(/*sTotalPasivos1*/"0").ToString("###,##0.00"), letravalorTot));
							//celd28.Border = Rectangle.NO_BORDER;
							celd28.HorizontalAlignment = Element.ALIGN_RIGHT;
								
								tfinf8.AddCell(celd28);

								//PdfPCell celd29 = new PdfPCell(new Phrase(sTotalPasivos1, TipoLetraSubTitulo));
								//celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
								//celd29.BackgroundColor = new BaseColor(198, 224, 180);
								//celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
								//celd29.UseVariableBorders = true;
								//celd29.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
								//tInfoFinanGarante.AddCell(celd29);

								//-----------------------------------------
								///Patrimonio con porcentaje
								///
								decimal dPatrimonioPorcentajeGar = 0;

								if (Convert.ToDecimal(/*sPatrimonio1*/"0") == 0 || Convert.ToDecimal(/*sTotalActivos1*/"0") == 0)
								{
									sPatrimonio1 = "0";
									sTotalActivos1 = "0";
									dPatrimonioPorcentajeGar = 0;
								}
								else
								{
									dPatrimonioPorcentajeGar = (Convert.ToDecimal(/*sPatrimonio1*/"0") * 100) / Convert.ToDecimal(/*sTotalActivos1*/"0");
								}

								PdfPCell celd30 = new PdfPCell(new Phrase("PATRIMONIO(Activos - Pasivos)  $ " + Convert.ToDecimal(/*sPatrimonio1*/"0").ToString("###,##0.00") + "  " + Convert.ToDecimal(dPatrimonioPorcentajeGar).ToString("###,##0.00") + " %", TipoLetraSubTitulo));
								celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
								
								celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
								celd30.UseVariableBorders = true;
								celd30.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								celd30.BorderColorTop = new BaseColor(226, 239, 218);
								tfinf4.AddCell(celd30);


								//tfinf4.AddCell(cellPasPat);

								//tfinf4.AddCell(cellPat)

								PdfPCell celd31 = new PdfPCell(new Phrase("\n" + "$ " + Convert.ToDecimal(/*sPatrimonio1*/"0").ToString("###,##0.00"), TipoLetraSubTitulo));
								celd31.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celd31.BackgroundColor = new BaseColor(198, 224, 180);
								celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
								tInfoFinanGarante.AddCell(celd31);


								PdfPCell celd32 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
								celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celd32.HorizontalAlignment = Element.ALIGN_LEFT;
								celd32.UseVariableBorders = true;
								celd32.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
								tInfoFinanGarante.AddCell(celd32);

								PdfPCell celd33 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
								celd33.BorderColor = iTextSharp.text.BaseColor.BLACK;
								celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
								celd33.UseVariableBorders = true;
								celd33.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
								tInfoFinanGarante.AddCell(celd33);

							}


							PdfPCell celda2 = new PdfPCell((tInfoActivosGar));
							celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
							celda2.HorizontalAlignment = Element.ALIGN_LEFT;
							celda2.UseVariableBorders = true;
							//celda2.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
							celda2.BorderWidth = 2;
							tfinf6.AddCell(celda2);

							PdfPCell celda3 = new PdfPCell((tInfoPasivosGar));
							celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
							celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
							celda3.UseVariableBorders = true;
							celda3.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
							celda3.BorderWidth = 2;
							tfinf6.AddCell(celda3);

							PdfPCell celdaInfofin = new PdfPCell((tInfTec6));
							/*celdaInfofin.UseVariableBorders = true;
							celdaInfofin.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin.BorderColorRight = iTextSharp.text.BaseColor.BLACK;*/
							//celdaInfofin.BorderColor = new BaseColor(36, 113, 163);
							//celdaInfofin.BorderWidth = 2;

							tCuadrofinf.AddCell(celdaInfofin);

						
							PdfPCell celdaInfofin1 = new PdfPCell((tfinf6));
							celdaInfofin1.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin1.UseVariableBorders = true;
							//celdaInfofin1.BorderColorBottom = new BaseColor(226, 239, 218);
							celdaInfofin1.BorderWidth = 2;
							tCuadrofinf.AddCell(celdaInfofin1);

							PdfPCell celdaInfofin2 = new PdfPCell((tfinf8));
							celdaInfofin2.BorderColor = new BaseColor(226, 239, 218);
							celdaInfofin2.UseVariableBorders = true;
							celdaInfofin2.BorderColorBottom = new BaseColor(226, 239, 218);
							celdaInfofin2.BorderColorTop = new BaseColor(226, 239, 218);
							celdaInfofin2.BorderColorLeft = new BaseColor(226, 239, 218);
							celdaInfofin2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin2.BorderWidth = 2;
							tCuadrofinf.AddCell(celdaInfofin2);

							PdfPCell celdaInfofin3 = new PdfPCell((tfinf4));
							celdaInfofin3.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin3.UseVariableBorders = true;
							celdaInfofin3.BorderColorBottom = new BaseColor(226, 239, 218);
							celdaInfofin3.BorderColorTop = new BaseColor(226, 239, 218);
							celdaInfofin3.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin3.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin3.BorderWidth = 2;
							tCuadrofinf.AddCell(celdaInfofin3);

							PdfPCell celdaInfofin4 = new PdfPCell((tfinf9));
							celdaInfofin4.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin4.UseVariableBorders = true;
							celdaInfofin4.BorderColorBottom = new BaseColor(226, 239, 218);
							celdaInfofin4.BorderWidth = 2;
							tCuadrofinf.AddCell(celdaInfofin4);

							Doc.Add(tCuadrofinf);

							//Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf9); //Doc.Add(tfinf4a);
							//Doc.Add(tInfoGarante);
						}
						else
						{

							PdfPCell celdb = new PdfPCell((tfinf));
							celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
							celdb.UseVariableBorders = true;
							celdb.Colspan = 2;
							celdb.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
							celdb.BorderWidth = 1;
							celdb.HorizontalAlignment = Element.ALIGN_LEFT;
							tfinf6.AddCell(celdb);

							PdfPCell celda1c = new PdfPCell((tfinf1));
							celda1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
							celda1c.HorizontalAlignment = Element.ALIGN_RIGHT;
							celda1c.UseVariableBorders = true;
							celda1c.Colspan = 2;
							celda1c.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
							celda1c.BorderWidth = 1;
							tfinf6.AddCell(celda1c);

							PdfPCell celdaInfofin = new PdfPCell((tInfTec6));
							/*celdaInfofin.BorderColor = new BaseColor(36, 113, 163);
							celdaInfofin.UseVariableBorders = true;
							celdaInfofin.BorderColorBottom = new BaseColor(36, 113, 163);
							celdaInfofin.BorderWidth = 1;*/
							tCuadrofinf.AddCell(celdaInfofin);

							PdfPCell celdaInfofin1 = new PdfPCell((tfinf6));
							celdaInfofin1.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin1.UseVariableBorders = true;
							celdaInfofin1.BorderColorBottom = new BaseColor(226, 239, 218);
							celdaInfofin1.BorderWidth = 1;
							tCuadrofinf.AddCell(celdaInfofin1);

							PdfPCell celdaInfofin2 = new PdfPCell((tfinf8));
							celdaInfofin2.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin2.UseVariableBorders = true;
							celdaInfofin2.BorderColorBottom = new BaseColor(226, 239, 218);
							celdaInfofin2.BorderWidth = 1;
							tCuadrofinf.AddCell(celdaInfofin2);

							PdfPCell celdaInfofin3 = new PdfPCell((tfinf4));
							celdaInfofin3.BorderColor = iTextSharp.text.BaseColor.BLACK;
							celdaInfofin3.UseVariableBorders = true;
							celdaInfofin3.BorderColorBottom = new BaseColor(226, 239, 218);
							celdaInfofin3.BorderWidth = 1;
							tCuadrofinf.AddCell(celdaInfofin3);

							Doc.Add(tCuadrofinf);
						}

					}
					catch (Exception ex)
					{
						OKMessageBox1.ShowMessage("" + ex, "Exception : SITUACIÓN FINANCIERA ECONOMICA DEL DEUDOR");
						Doc.Close();
						return null;
					}

				}
				//***************************FIN SITUACION FINANCIERA ECONIMICA*************


				//***************************INFORMACIÓN DEL GARANTE************************
				//DataSet dsGar = (new clsInformacionInSitu((objGeneral)Session["servidor"])).InformacionGarantes(((objUsario)Session["usuarios"]).SCodigoEmp, txtNumCreditos.Text, out sPV_Error, out sError);

				if (dsGar1.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
				{
					try
					{
						Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

						Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
						Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
						Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLACK);

						Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
						Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

						PdfPTable tInfoGarante = new PdfPTable(7);
						tInfoGarante.WidthPercentage = 100;
						tInfoGarante.TotalWidth = page.Width - 90;
						tInfoGarante.HorizontalAlignment = 0;
						float[] widthsInfoGarante = new float[] { .2f, .1f, .1f, .1f, .1f, .1f, .1f };
						tInfoGarante.SetWidths(widthsInfoGarante);

					}
					catch (Exception ex)
					{
						OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN GARANTE");
						Doc.Close();
						return null;
					}
				}
				//*******************************FIN INFORMACIÓN GARANTE**********************************

				try
				{
					Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
					Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL, BaseColor.BLACK);
					Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

					PdfPTable tObsMotivoOtorCred = new PdfPTable(2);
					tObsMotivoOtorCred.WidthPercentage = 100;
					tObsMotivoOtorCred.TotalWidth = page.Width - 90;
					tObsMotivoOtorCred.HorizontalAlignment = 0;
					float[] widthsObdMotivoOtorCred = new float[] { .06f, .6f };
					tObsMotivoOtorCred.SetWidths(widthsObdMotivoOtorCred);

					PdfPTable tObsMotivoOtorCred1 = new PdfPTable(1);
					tObsMotivoOtorCred1.WidthPercentage = 100;
					tObsMotivoOtorCred1.TotalWidth = page.Width - 90;
					tObsMotivoOtorCred1.HorizontalAlignment = 0;
					float[] widthsObdMotivoOtorCred1 = new float[] { 6 };
					tObsMotivoOtorCred1.SetWidths(widthsObdMotivoOtorCred1);


				PdfPCell celbas41 = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
				celbas41.Border = Rectangle.NO_BORDER;
				celbas41.HorizontalAlignment = Element.ALIGN_LEFT;
				celbas41.Colspan = 7;
				tObsMotivoOtorCred1.AddCell(celbas41);


				PdfPCell celdAux6 = new PdfPCell(new Phrase("________________________________________________________________________________________________________________", TipoLetraSubTitulo));
				celdAux6.Border = Rectangle.NO_BORDER;
				celdAux6.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux6.Colspan = 7;
				tObsMotivoOtorCred1.AddCell(celdAux6);


				PdfPCell celdAux61 = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
				celdAux61.Border = Rectangle.NO_BORDER;
				celdAux61.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux61.Colspan = 7;
				tObsMotivoOtorCred1.AddCell(celdAux61);



				PdfPCell celd0 = new PdfPCell(new Phrase("OBSERVACIONES Y ACLARATORIAS\n", TipoLetraSubTitulo));
				celd0.Border = Rectangle.NO_BORDER;
				celd0.HorizontalAlignment = Element.ALIGN_CENTER;
					celd0.Colspan = 2;
					tObsMotivoOtorCred.AddCell(celd0);

				PdfPCell celdAux611 = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
				celdAux611.Border = Rectangle.NO_BORDER;
				celdAux611.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux611.Colspan = 7;
				tObsMotivoOtorCred1.AddCell(celdAux611);
				//me quede aqui

				decimal v1 = 1, v2 = 0, v3 = 0;

					for (int i = 0; i < dsGar1.Tables[7].Rows.Count; i++)
					{
						PdfPCell celd1 = new PdfPCell(new Phrase(v1 + ".-", TipoLetraNormal));
						
						celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
						tObsMotivoOtorCred.AddCell(celd1);

						PdfPCell celd2 = new PdfPCell(new Phrase(dsGar1.Tables[7].Rows[i]["OBSERVACIONES"].ToString(), TipoLetraNormal));
						
						celd2.HorizontalAlignment = Element.ALIGN_LEFT;
						celd2.Colspan = 3;
						tObsMotivoOtorCred.AddCell(celd2);
						try
						{
							v1 = v1 + 1;
						}
						catch { }

					}


					PdfPCell celdObs = new PdfPCell((tObsMotivoOtorCred));
					celdObs.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celdObs.UseVariableBorders = true;
					celdObs.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
					
					celdObs.BorderWidth = 0;

					tObsMotivoOtorCred1.AddCell(celdObs);
					Doc.Add(tObsMotivoOtorCred1);

				}
				catch (Exception ex)
				{
					OKMessageBox1.ShowMessage("" + ex, "Exception : MOTIVO OTORGAMIENTO CRÉDITO");
					Doc.Close();
					return null;
				}

				//********************FIN OBSERVACIONES Y MOTIVO PARA OTORGAR EL CREDITO******************


				//**********************NOTA FINAL Y FIRMA***********************
				try
				{
					/*DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo "
																   + "from sifv_usuarios_sistema where codigo_sucursal = (case when " + objUse.SCodSuc + " = 18 then 9 when " + objUse.SCodSuc + " = 19 then 8 else " + objUse.SCodSuc + " end) "
																   + "and trim(usu_cargo)like '%Jefe de Agencia%' and estado = 'A'", out sError));*/

					DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
																					"from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
																					"where v.codigo_ventanilla = " + objUse.SCodSuc + " union " +
																					"select  " + objUse.SCodSuc + " codigo_ventanilla from dual ))   and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
																					"from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + objUse.SCodSuc + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
																					"end and estado = 'A'", out sError));

					if (sError.Length == 0)
					{
						if (dtJefeAge.Tables[0].Rows.Count == 0)
						{
							OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
													  "Sucursal: " + objUse.SCodSuc);
							Doc.Close();
							return null;
						}
					}
					else
					{
						OKMessageBox1.ShowMessage(sError, "ERROR : DATOS JEFE DE AGENCIA");
						Doc.Close();
						return null;
					}

					Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
					Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD, BaseColor.BLACK);
				Font TipoLetraTituloA = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);


				PdfPTable tNotaFinFirma1 = new PdfPTable(3);
					tNotaFinFirma1.WidthPercentage = 100;
					tNotaFinFirma1.TotalWidth = page.Width - 90;
					tNotaFinFirma1.HorizontalAlignment = 0;
					float[] widthsNotaFinFirma1 = new float[] { .3f, .1f, .2f };
					tNotaFinFirma1.SetWidths(widthsNotaFinFirma1);

					PdfPTable tNotaFinFirma2 = new PdfPTable(1);
					tNotaFinFirma2.WidthPercentage = 100;
					tNotaFinFirma2.TotalWidth = page.Width - 90;
					tNotaFinFirma2.HorizontalAlignment = 0;
					float[] widthsNotaFinFirma2 = new float[] { 5f };
					tNotaFinFirma2.SetWidths(widthsNotaFinFirma2);

				PdfPCell celbas411 = new PdfPCell(new Phrase(" ", TipoLetraTituloA));
				celbas411.Border = Rectangle.NO_BORDER;
				celbas411.HorizontalAlignment = Element.ALIGN_LEFT;
				celbas411.Colspan = 7;
				tNotaFinFirma2.AddCell(celbas411);


				PdfPCell celdAux61 = new PdfPCell(new Phrase("________________________________________________________________________________________________________________", TipoLetraTituloA));
				celdAux61.Border = Rectangle.NO_BORDER;
				celdAux61.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux61.Colspan = 7;
				tNotaFinFirma2.AddCell(celdAux61);


				PdfPCell celdAux611 = new PdfPCell(new Phrase(" ", TipoLetraTituloA));
				celdAux611.Border = Rectangle.NO_BORDER;
				celdAux611.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux611.Colspan = 7;
				tNotaFinFirma2.AddCell(celdAux611);

				PdfPCell celd1a = new PdfPCell(new Phrase("RECOMENDACIÓN\n", TipoLetraTituloA));
				celd1a.Border = Rectangle.NO_BORDER;
				celd1a.HorizontalAlignment = Element.ALIGN_CENTER;
					celd1a.UseVariableBorders = true;
					celd1a.BorderColorBottom = new BaseColor(36, 113, 163);
					celd1a.Colspan = 3;
					tNotaFinFirma1.AddCell(celd1a);

				PdfPCell celdAux612 = new PdfPCell(new Phrase("\n", TipoLetraTituloA));
				celdAux612.Border = Rectangle.NO_BORDER;
				celdAux612.HorizontalAlignment = Element.ALIGN_CENTER;
				celdAux612.Colspan = 7;
				tNotaFinFirma2.AddCell(celdAux612);

				PdfPCell celdfirma = new PdfPCell((tNotaFinFirma1));
					celdfirma.BorderColor = new BaseColor(36, 113, 163);
					celdfirma.UseVariableBorders = true;
					celdfirma.BorderColorTop = new BaseColor(36, 113, 163);
					celdfirma.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
					celdfirma.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
					celdfirma.BorderWidth = 0;

					tNotaFinFirma2.AddCell(celdfirma);

					//  Doc.Add(tNotaFinFirma1);

					PdfPTable tNotaFinFirma = new PdfPTable(3);
					tNotaFinFirma.WidthPercentage = 100;
					tNotaFinFirma.TotalWidth = page.Width - 90;
					tNotaFinFirma.HorizontalAlignment = 0;
					float[] widthsNotaFinFirma = new float[] { .3f, .1f, .2f };
					tNotaFinFirma.SetWidths(widthsNotaFinFirma);


					PdfPCell celd1 = new PdfPCell(new Phrase("Declaro bajo juramento que la presente solicitud de tarjeta de crédito cumple con las políticas y " +
															 "nomartiva interna para la concesión de la tarjeta, mismo que responde a un análisis técnico y " +
															 "responsable por lo que recomiendo la aprobación del mismo, de no ser así me someto a lo que " +
															 "determina las leyes civiles y penales vigentes de la Republica de Ecuador.\n", TipoLetraNormal));
					celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
					
					celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
					tNotaFinFirma.AddCell(celd1);

					PdfPCell celd2 = new PdfPCell(new Phrase("Nombre\n______________________\n\n\n\n                FIRMA", TipoLetraTitulo));
					celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celd2.VerticalAlignment = Element.ALIGN_CENTER;
					tNotaFinFirma.AddCell(celd2);

					PdfPCell celd3 = new PdfPCell(new Phrase("JEFATURA / SUPERIOR\n _____________________________________________\n\n\n\n" + dtJefeAge.Tables[0].Rows[0]["nombre"].ToString(), TipoLetraTitulo));
					celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celd3.HorizontalAlignment = Element.ALIGN_CENTER;
					tNotaFinFirma.AddCell(celd3);


				


				PdfPTable tNotaFinFirma6 = new PdfPTable(3);
				tNotaFinFirma6.WidthPercentage = 100;
				tNotaFinFirma6.TotalWidth = page.Width - 90;
				tNotaFinFirma6.HorizontalAlignment = 0;
				float[] widthsNotaFinFirma6 = new float[] { .3f, .1f, .2f };
				tNotaFinFirma6.SetWidths(widthsNotaFinFirma6);


				PdfPCell celd4 = new PdfPCell(new Phrase("APROBADO   [ ]                 NEGADO  [ ]  ", TipoLetraTitulo));
					celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd4.HorizontalAlignment = Element.ALIGN_LEFT;
					celd4.UseVariableBorders = true;
					celd4.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
					celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
					celd4.Colspan = 3;
					tNotaFinFirma6.AddCell(celd4);

					PdfPCell celd5 = new PdfPCell(new Phrase("\n\n\n                                                     \n"
					+ "                   PRESIDENTE                                                                                       VOCAL                                                                ANALISTA ", TipoLetraTitulo));
					celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd5.HorizontalAlignment = Element.ALIGN_LEFT;
					celd5.UseVariableBorders = true;
					celd5.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
					celd5.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
					celd5.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
					celd5.Colspan = 3;
					tNotaFinFirma6.AddCell(celd5);

					//PdfPCell celd6 = new PdfPCell(new Phrase("\n\n\n\n\n", TipoLetraTitulo));
					//celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd6.HorizontalAlignment = Element.ALIGN_LEFT;
					//celd6.UseVariableBorders = true;
					//celd6.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
					//celd6.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
					//celd6.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
					//celd6.Colspan = 3;
					//tNotaFinFirma.AddCell(celd6);


					PdfPCell celdfirma1 = new PdfPCell((tNotaFinFirma));
					celdfirma1.BorderColor = iTextSharp.text.BaseColor.BLACK;
					celdfirma1.UseVariableBorders = true;
					celdfirma1.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
					celdfirma1.BorderWidth = 0;

					tNotaFinFirma2.AddCell(celdfirma1);
					Doc.Add(tNotaFinFirma2);
				Doc.Add(tNotaFinFirma6);

				//Doc.Add(tNotaFinFirma);

				#region FIRMAS DIGITAL
				//PdfPTable tFirmaDigital = new PdfPTable(3);
				//tFirmaDigital.WidthPercentage = 100;
				//tFirmaDigital.TotalWidth = page.Width - 90;
				//tFirmaDigital.HorizontalAlignment = 0;
				//float[] widthstFirmaDigital = new float[] { .3f, .3f, .3f };
				//tFirmaDigital.SetWidths(widthstFirmaDigital);

				//PdfPCell FD1 = new PdfPCell(new Phrase("", TipoLetraTitulo));
				//FD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
				//FD1.HorizontalAlignment = Element.ALIGN_LEFT;
				//tFirmaDigital.AddCell(FD1);

				//PdfPCell FD2 = new PdfPCell(new Phrase("Eco. Henry Morocho\n"
				//										+ "DIRECTOR DE NEGOCIOS", TipoLetraTitulo));
				//FD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
				//FD2.HorizontalAlignment = Element.ALIGN_CENTER;
				//tFirmaDigital.AddCell(FD2);

				//PdfPCell FD3 = new PdfPCell(new Phrase(""
				//									 + "ANALISTA DE CRÉDITO", TipoLetraTitulo));
				//FD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
				//FD3.HorizontalAlignment = Element.ALIGN_CENTER;
				//tFirmaDigital.AddCell(FD3);
				//Doc.Add(tFirmaDigital);
				#endregion

			}
				catch (Exception ex)
				{
					OKMessageBox1.ShowMessage("" + ex, "FIRMA INFORMACIÓN");
					Doc.Close();
					return null;
				}
				//**********************FIN NOTA FINAL Y FIRMA***********************


				Doc.Close();
				string path = fic;

				WebClient client = new WebClient();
				Byte[] buffer = client.DownloadData(path);

				if (buffer != null)
				{

				return path;

			}
			return null;

		}
		catch (Exception ex)
		{
			OKMessageBox1.ShowMessage("" + ex, "Exception : IMPRIMIR PDF");
			return null;
		}

	}
}




public class HeaderFooterActa : PdfPageEventHelper
{

	r2d2 r = new r2d2();

	// This is the contentbyte object of the writer
	PdfContentByte cb;

	// we will put the final number of pages in a template
	PdfTemplate headerTemplate, footerTemplate;

	// this is the BaseFont we are going to use for the header / footer
	BaseFont bf = null;

	// This keeps track of the creation time
	DateTime PrintTime = DateTime.Now;


	#region Fields
	private string _header;
	#endregion

	#region Properties
	public string Header
	{
		get { return _header; }
		set { _header = value; }
	}
	#endregion


	public override void OnOpenDocument(PdfWriter writer, Document document)
	{
		try
		{
			PrintTime = DateTime.Now;
			bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
			cb = writer.DirectContent;
			headerTemplate = cb.CreateTemplate(100, 100);
			footerTemplate = cb.CreateTemplate(50, 50);
		}
		catch (DocumentException de)
		{
			//handle exception here
		}
		catch (System.IO.IOException ioe)
		{
			//handle exception here
		}
	}

	public override void OnStartPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
	{
		base.OnStartPage(writer, document);

		iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

		iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD | Font.UNDERLINE, iTextSharp.text.BaseColor.BLACK);

		PdfPTable tablaCabecera = new PdfPTable(2);
		tablaCabecera.WidthPercentage = 100;
		tablaCabecera.TotalWidth = document.PageSize.Width;
		tablaCabecera.HorizontalAlignment = 0;
		float[] widthstablaCabecera = new float[] { .2f, .5f };
		tablaCabecera.SetWidths(widthstablaCabecera);

		iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
		imagen.BorderWidth = 0;
		imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
		imagen.UseVariableBorders = true;
		imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
		float percentage = 0.0f;
		percentage = 100 / imagen.Width;
		imagen.ScalePercent(percentage * 100);

		PdfPCell celdaImg = new PdfPCell((imagen));
		celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
		celdaImg.UseVariableBorders = true;
		celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
		celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
		celdaImg.PaddingTop = 10f;
		celdaImg.PaddingBottom = 0f;
		celdaImg.PaddingLeft = 10f;
		celdaImg.PaddingRight = 10f;
		celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
		celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
		tablaCabecera.AddCell(celdaImg);

		// A gregar tabla para titulo

		PdfPTable tTitIni = new PdfPTable(1);
		tTitIni.WidthPercentage = 100;
		tTitIni.TotalWidth = document.PageSize.Width - 90;
		tTitIni.HorizontalAlignment = 0;
		float[] widthstTitIni = new float[] { .5f };
		tTitIni.SetWidths(widthstTitIni);

		PdfPCell celd = new PdfPCell(new Phrase("SOLICITUD DE TARJETA DE CRÉDITO MASTERCARD\n\n", baseFontBig));
		celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
		celd.HorizontalAlignment = Element.ALIGN_CENTER;
		celd.VerticalAlignment = Element.ALIGN_BOTTOM;
		tTitIni.AddCell(celd);

		PdfPCell celdaImg1 = new PdfPCell((tTitIni));
		celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
		celdaImg1.UseVariableBorders = true;
		celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
		celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
		celdaImg1.PaddingTop = 0f;
		celdaImg1.PaddingBottom = 0f;
		celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
		celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
		tablaCabecera.AddCell(celdaImg1);

		/*  String text = "Page " + writer.PageNumber + " of ";

          //Add paging to header
          {
              cb.BeginText();
              cb.SetFontAndSize(bf, 12);
              cb.SetTextMatrix(document.PageSize.GetRight(200), document.PageSize.GetTop(45));
              cb.ShowText(text);
              cb.EndText();
              float len = bf.GetWidthPoint(text, 12);
              //Adds "12" in Page 1 of 12
              cb.AddTemplate(headerTemplate, document.PageSize.GetRight(200) + len, document.PageSize.GetTop(45));
          }
          //Add paging to footer
          {
              cb.BeginText();
              cb.SetFontAndSize(bf, 12);
              cb.SetTextMatrix(document.PageSize.GetRight(180), document.PageSize.GetBottom(30));
              cb.ShowText(text);
              cb.EndText();
              float len = bf.GetWidthPoint(text, 12);
              cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(30));
          }
       */

		//call WriteSelectedRows of PdfTable. This writes rows from PdfWriter in PdfTable
		//first param is start row. -1 indicates there is no end row and all the rows to be included to write
		//Third and fourth param is x and y position to start writing
		tablaCabecera.WriteSelectedRows(0, -1, 0, document.PageSize.Height - 10, writer.DirectContent);


		PdfPTable tablaFooter = new PdfPTable(1); //2
		tablaFooter.WidthPercentage = 100;
		tablaFooter.TotalWidth = document.PageSize.Width;
		tablaFooter.HorizontalAlignment = 0;


		iTextSharp.text.Image imagenFooter = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\EntregaTC_footer.png");
		imagenFooter.BorderWidth = 0;
		imagenFooter.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
		imagenFooter.UseVariableBorders = true;
		imagenFooter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;

		PdfPCell celdaImgFootter = new PdfPCell((imagenFooter));
		celdaImgFootter.HorizontalAlignment = Element.ALIGN_RIGHT;
		celdaImgFootter.UseVariableBorders = true;
		celdaImgFootter.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
		celdaImgFootter.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
		celdaImgFootter.PaddingTop = 0f;
		celdaImgFootter.PaddingBottom = 0f;
		celdaImgFootter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
		celdaImgFootter.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
		tablaFooter.AddCell(celdaImgFootter);

		tablaFooter.WriteSelectedRows(0, -1, 0, document.PageSize.GetBottom(200), writer.DirectContent);
	}

	public override void OnCloseDocument(PdfWriter writer, Document document)
	{
		base.OnCloseDocument(writer, document);

		headerTemplate.BeginText();
		headerTemplate.SetFontAndSize(bf, 12);
		headerTemplate.SetTextMatrix(0, 0);
		headerTemplate.ShowText((writer.PageNumber - 1).ToString());
		headerTemplate.EndText();

		footerTemplate.BeginText();
		footerTemplate.SetFontAndSize(bf, 12);
		footerTemplate.SetTextMatrix(0, 0);
		footerTemplate.ShowText((writer.PageNumber - 1).ToString());
		footerTemplate.EndText();

	}
}

