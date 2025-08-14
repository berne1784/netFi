using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Collections.Specialized;
using Neodynamic.SDK.Web;
using System.IO;
using iTextSharp.text.pdf;
using System.Net;
using iTextSharp.text;
using CapaDeDatosSeguridades;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
	/// <summary>
	/// ////AUTOR: J.CHACHO
	/// </summary>
	string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
	const string CODIGO_OPCION = "C13_F_CAJ11_C";

	protected void Page_Load(object sender, EventArgs e)
	{//tareas iniciales
		preparaImpresionNeo();

		SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
		SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
		SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
		SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);
		SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
		SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);

		if (Session["usuarios"] == null)
			Response.Redirect("~/Default.aspx");
		if (!IsPostBack)
		{
			string sMensajeError, sEtiqueta;

			txtFechaFix.Text = System.DateTime.Now.ToString();
			//txtFechaBus.Text = System.DateTime.Now.ToShortDateString();

			objUsario objUse = (objUsario)Session["usuarios"];
			objGeneral objGen = (objGeneral)Session["servidor"];
			DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);

			cmbMoneda.DataSource = dti.Tables[0];
			cmbMoneda.DataTextField = "descripcion_moneda";
			cmbMoneda.DataValueField = "CODIGO_MONEDA";
			cmbMoneda.DataBind();
			cmbMoneda_TextChanged(null, null);
			CargarBilletes();

			txtNumAperturah.Attributes.Add("style", "Display:none;");


			Button1.Attributes.Add("style", "Display:none");
			//cmdReimprimir.Visible = false; //OJO

			txtAperEfectivo.Attributes.Add("readonly", "readonly");
			txtSaldoEfectivo.Attributes.Add("readonly", "readonly");
			txtArqueoEfectivo.Attributes.Add("readonly", "readonly");
			txtDiferenciaEfectivo.Attributes.Add("readonly", "readonly");

			txtAperCheque.Attributes.Add("readonly", "readonly");
			txtSaldoCheques.Attributes.Add("readonly", "readonly");
			txtArqueCheques.Attributes.Add("readonly", "readonly");
			txtDiferenciaCheques.Attributes.Add("readonly", "readonly");

			txtTotalTotal.Attributes.Add("readonly", "readonly");
			txtTotalIngresos.Attributes.Add("readonly", "readonly");
			txtTotalEgresos.Attributes.Add("readonly", "readonly");
			txtTotalCheques.Attributes.Add("readonly", "readonly");
			TotalTotal.Attributes.Add("readonly", "readonly");
			txtNumCierre.Attributes.Add("readonly", "readonly");

			txtNumCierre.Attributes.Add("style", "TEXT-ALIGN: right");
			txtMoneda0.Attributes.Add("style", "TEXT-ALIGN: right");
			txtNumApertura.Attributes.Add("style", "TEXT-ALIGN: right");
			txtAperEfectivo.Attributes.Add("style", "TEXT-ALIGN: right");
			txtSaldoEfectivo.Attributes.Add("style", "TEXT-ALIGN: right");
			txtArqueoEfectivo.Attributes.Add("style", "TEXT-ALIGN: right");
			txtDiferenciaEfectivo.Attributes.Add("style", "TEXT-ALIGN: right");
			txtAperCheque.Attributes.Add("style", "TEXT-ALIGN: right");
			txtSaldoCheques.Attributes.Add("style", "TEXT-ALIGN: right");
			txtArqueCheques.Attributes.Add("style", "TEXT-ALIGN: right");
			txtDiferenciaCheques.Attributes.Add("style", "TEXT-ALIGN: right");
			txtTotalTotal.Attributes.Add("style", "TEXT-ALIGN: right");
			txtTotalIngresos.Attributes.Add("style", "TEXT-ALIGN: right");
			txtTotalEgresos.Attributes.Add("style", "TEXT-ALIGN: right");
			txtTotalCheques.Attributes.Add("style", "TEXT-ALIGN: right");
			TotalTotal.Attributes.Add("style", "TEXT-ALIGN: right");


			cmdReimprimir.Visible = false;
			btnImpTransacUsr.Enabled = false;

			aux.Text = "0";
			cargarAperturaPrevia();

			ConsultaPermisosUsuarios(out sMensajeError, out sEtiqueta);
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
		}
	}

	public void ConsultaPermisosUsuarios(out string sMensaje, out string sEtiqueta)
	{
		sMensaje = "";
		sEtiqueta = "";
		string PV_Error;
		try
		{
			DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ConsultaUsuariosPermisos(((objUsario)Session["usuarios"]).SCodigoUser, "C13_F_CAJ11_C", out sError, out PV_Error);
			if (sError.Length == 0)
			{
				if (PV_Error.Length == 0)
				{
					if (dt.Tables[0].Rows.Count != 0)
					{
						if (dt.Tables[0].Rows[0]["habilitar"].ToString() == "S")
						{
							pnlsaldoEfectivo.Visible = true;
							pnlDiferenciaEfectivo.Visible = true;

							pnlSaldoCheques.Visible = true;
							pnlDiferenciaCheques.Visible = true;

							pnlSaldoTotal.Visible = true;
						}
						else
						{
							pnlsaldoEfectivo.Visible = false;
							pnlDiferenciaEfectivo.Visible = false;

							pnlSaldoCheques.Visible = false;
							pnlDiferenciaCheques.Visible = false;

							pnlSaldoTotal.Visible = false;
						}
					}
					else
					{
						pnlsaldoEfectivo.Visible = false;
						pnlDiferenciaEfectivo.Visible = false;

						pnlSaldoCheques.Visible = false;
						pnlDiferenciaCheques.Visible = false;

						pnlSaldoTotal.Visible = false;
					}
				}
				else
				{
					sEtiqueta = "MENSAJE_BD : USUARIOS PERMISOS";
					sMensaje = PV_Error;
				}
			}
			else
			{
				sEtiqueta = "ERROR : USUARIOS PERMISOS";
				sMensaje = sError;
			}
		}
		catch (Exception ex)
		{
			sEtiqueta = "Exception: USUARIOS PERMISOS";
			sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
		}
	}


	private void preparaImpresionNeo()
	{

		if (WebClientPrint.ProcessPrintJob(Request))
		{

			//agregarTexto();

			bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
			string printerName = Server.UrlDecode(Request["printerName"]);

			//full path of the txt file to be printed

			string sIP = Request.UserHostAddress;
			string txtFilePath = @"c:\tmpo\cie_" + sIP + ".txt";

			//create a temp file name for our txt file...
			string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);

			//Create a PrintFile object with the txt file
			PrintFile file = new PrintFile(txtFilePath, fileName);
			//Create a ClientPrintJob and send it back to the client!  


			ClientPrintJob cpj = new ClientPrintJob();
			cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

			//set client printer...
			if (useDefaultPrinter || printerName == "null")
				cpj.ClientPrinter = new DefaultPrinter();
			else
				cpj.ClientPrinter = new InstalledPrinter(printerName);
			//send it...
			cpj.SendToClient(Response);

		}
	}

	private void agregarTexto(List<string> L)
	{
		string sIP = Request.UserHostAddress;
		string fic = @"c:\tmpo\cie_" + sIP + ".txt";

		try
		{
			System.IO.File.Delete(fic);
		}
		catch { }

		string texto = "";

		System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
		for (int i = 0; i < L.Count; i++)
		{
			texto = L[i];
			sw.WriteLine(texto);
		}
		sw.Close();

		ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

	}


	private void agregarTexto1(List<string> L, bool q)
	{
		r2d2 r = new r2d2();

		string sIP = Request.UserHostAddress;
		string fic = r.pathTemp + @"temp\cie_" + sIP + ".txt";

		try
		{
			System.IO.File.Delete(fic);
		}
		catch { }

		string texto = "";

		System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
		for (int i = 0; i < L.Count; i++)
		{
			texto = L[i];
			sw.WriteLine(texto);
		}

		sw.Close();

		if (q)
		{
			ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
			//ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
		}
		else
		{
			try
			{
				Response.ContentType = "text/plain";
				//fic = "temp/" + "rtrn_" + sIP + ".txt";
				//Response.Redirect(fic);
				FileInfo file = new FileInfo(fic); // full file path on disk
				Response.ClearContent(); // neded to clear previous (if any) written content
				Response.AddHeader("Content-Disposition",
					"attachment; filename=" + file.Name);
				Response.AddHeader("Content-Length", file.Length.ToString());

				Response.TransmitFile(file.FullName);
				Response.End();

			}
			catch { }
		}
	}


	private void cargarChequesArq()
	{
		string sError;
		objUsario objUse = (objUsario)Session["usuarios"];
		objGeneral objGen = (objGeneral)Session["servidor"];
		try
		{
			DataSet dt1 = (new clsInformacion(objGen)).CargarChequesArqueo(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodSuc, objUse.SCodAge,
				txtFechaFix.Text, objUse.SCodigoUser, txtFechHora.Text.Substring(0, 10), txtNumAperturah.Text, out sError);//txtFechHora.Text.Substring(0, 10)

			grdChequesD.DataSource = dt1.Tables[0];


			if (dt1.Tables[0].Rows.Count == 0)
				lkarqueo2.Text = "";
			else
				lkarqueo2.Text = ".....";

			grdChequesD.Visible = true;
			grdChequesD.DataBind();

			r2d2 r = new r2d2();


			//calcula suma de cheques para popup
			float totCredi = 0;
			float totDebi = 0;
			for (int i = 0; i < grdChequesD.Rows.Count; i++)
			{
				if (grdChequesD.Rows[i].Cells[4].Text.Equals("Credito"))
					totCredi = totCredi + float.Parse(grdChequesD.Rows[i].Cells[5].Text);
				else if (grdChequesD.Rows[i].Cells[4].Text.Equals("Debito"))
					totDebi = totDebi + float.Parse(grdChequesD.Rows[i].Cells[5].Text);
			}
			txtTotalEgresos.Text = r.solo(Convert.ToString(Math.Round(totDebi, 2)), ".");
			txtTotalIngresos.Text = r.solo(Convert.ToString(Math.Round(totCredi, 2)), ".");

			txtTotalCheques.Text = r.solo(Convert.ToString(Math.Round(totCredi - totDebi, 2)), ".");
			txtArqueCheques.Text = r.solo(txtTotalCheques.Text, ".");
			lkarqueo2.Text = ".....";

			//suma total en pantalla
			float a = float.Parse(txtSaldoCheques.Text);
			float b = float.Parse(txtSaldoEfectivo.Text);

			txtTotalTotal.Text = r.solo(Convert.ToString(Math.Round(a + b, 2)), ".");
		}
		catch (Exception ex)
		{
			txtTotalTotal.Text = "0.00";
		}

	}


	private void cargarAperturaPrevia()
	{//luego de seleccionar tipoMoneda

		string sNumeroApertura, sFechaHoraApertura, sAperturaEfec, sAperturaCheque, sCodigoMovimiento, sSadoEfectivo, sArqueoCheque, sError;

		objUsario objUse = (objUsario)Session["usuarios"];
		objGeneral objGen = (objGeneral)Session["servidor"];

		string sPVError;
		DataSet dt = (new clsInformacion(objGen)).CargarCerramientoCaja(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodSuc, objUse.SCodAge, txtFechaFix.Text, objUse.SCodigoUser,
			out sNumeroApertura, out sFechaHoraApertura, out sAperturaEfec, out sAperturaCheque, out sCodigoMovimiento, out sSadoEfectivo, out sArqueoCheque, out sPVError,
			out sError);

		//carga elementos al formulario

		r2d2 r = new r2d2();

		if (sPVError.Trim().Length == 0)
		{
			txtFechHora.Text = sFechaHoraApertura;
			txtNumAperturah.Text = sCodigoMovimiento;
			txtNumApertura.Text = sNumeroApertura;
			txtAperEfectivo.Text = r.solo(sAperturaEfec, ".");
			txtSaldoEfectivo.Text = r.solo(sSadoEfectivo, ".");
			txtAperCheque.Text = r.solo(sAperturaCheque, ".");
			txtSaldoCheques.Text = r.solo(sArqueoCheque, ".");
			txtArqueCheques.Text = r.solo(sArqueoCheque, ".");
			//txtArqueoEfectivo.Text = "0";
			txtDiferenciaEfectivo.Text = r.solo(sSadoEfectivo, ".");

			cargarChequesArq();
			cmdAceptarCierre.Enabled = true;
		}
		else
		{
			if (aux.Text.Trim().Equals("0"))
			{
				lblMensaje.Text = sPVError;
				lblMensaje.ForeColor = System.Drawing.Color.Red;
				SINOMessageBox2.ShowMessage(sPVError + " ¿Desea ir a apertura?");
				cmdAceptarCierre.Enabled = false;
				aux.Text = "1";
			}
		}
	}


	protected void cmdAceptarCierre_Click(object sender, EventArgs e)
	{
		SINOMessageBox3.ShowMessage("¿Está seguro de efectuar el Cierre de Caja?");
	}

	protected void cmdCerrar_Click(object sender, EventArgs e)
	{
		Response.Redirect("~/Default2.aspx");
	}

	protected void cmbMoneda_TextChanged(object sender, EventArgs e)
	{
		try
		{
			txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
			lblMenMoneda.Text = "";
		}
		catch
		{
			lblMenMoneda.Text = "No Existe la Moneda";
			txtMoneda0.Focus();
		}
	}
	protected void txtMoneda0_TextChanged(object sender, EventArgs e)
	{
		try
		{
			cmbMoneda.SelectedValue = txtMoneda0.Text;
			lblMenMoneda.Text = "";
		}
		catch
		{
			lblMenMoneda.Text = "No Existe la Moneda";
			txtMoneda0.Focus();
		}
	}

	public void CargarBilletes()
	{
		objUsario objUse = (objUsario)Session["usuarios"];
		objGeneral objGen = (objGeneral)Session["servidor"];
		DataSet dt1 = (new clsInformacion(objGen)).CargarDatosEfectivo(objUse.SCodigoEmp, txtMoneda0.Text, out sError);
		grdBilletes.DataSource = dt1.Tables[0];
		grdBilletes.Visible = true;
		grdBilletes.DataBind();
	}

	protected void DPFecha_TextChanged(object sender, EventArgs e)
	{
		cargarAperturaPrevia();
	}

	protected void ddlhora_TextChanged(object sender, EventArgs e)
	{
		cargarAperturaPrevia();
	}
	protected void ddlminuto_TextChanged(object sender, EventArgs e)
	{
		cargarAperturaPrevia();
	}

	protected void txtFechaFix_TextChanged(object sender, EventArgs e)
	{
		cargarAperturaPrevia();
	}

	private string suma(string s1, string s2)
	{
		if (s1.Trim().Length == 0)
			s1 = "0";
		if (s2.Trim().Length == 0)
			s2 = "0";
		float n = float.Parse(s1) + float.Parse(s2);
		//n = Math.Round(Convert.ToDouble(n), 2);
		r2d2 r = new r2d2();

		return r.solo(n.ToString(), ".");
	}

	private void preparaImpresion()
	{
		//objUsario objUse = (objUsario)Session["usuarios"];

		//cmdReimprimir.Attributes.Remove("style");
		//ReportParameterCollection reportpa = new ReportParameterCollection();
		//reportpa.Add(new ReportParameter("rp00", txtNumCierre.Text));
		//reportpa.Add(new ReportParameter("rp01", objUse.SNomApe));
		//reportpa.Add(new ReportParameter("rp02", txtFechHora.Text));
		//reportpa.Add(new ReportParameter("rp27", txtFechaFix.Text));
		//reportpa.Add(new ReportParameter("rp03", objUse.SNomAge));
		//reportpa.Add(new ReportParameter("rp04", cmbMoneda.SelectedItem.Text));
		//reportpa.Add(new ReportParameter("rp05", txtNumApertura.Text));

		//reportpa.Add(new ReportParameter("rp06", txtAperEfectivo.Text));
		//reportpa.Add(new ReportParameter("rp07", txtAperCheque.Text));
		//reportpa.Add(new ReportParameter("rp08", suma(txtAperEfectivo.Text, txtAperCheque.Text)));

		//////ojo


		//reportpa.Add(new ReportParameter("rp09", TotalTotal.Text));
		//reportpa.Add(new ReportParameter("rp10", txtTotalIngresos.Text));
		//reportpa.Add(new ReportParameter("rp11", suma(TotalTotal.Text, txtTotalIngresos.Text)));

		//reportpa.Add(new ReportParameter("rp12", "0"));
		//reportpa.Add(new ReportParameter("rp13", txtTotalEgresos.Text));
		//reportpa.Add(new ReportParameter("rp14", suma("0", txtTotalEgresos.Text)));
		///////

		//reportpa.Add(new ReportParameter("rp15", txtSaldoEfectivo.Text));
		//reportpa.Add(new ReportParameter("rp16", txtSaldoCheques.Text));
		//reportpa.Add(new ReportParameter("rp17", suma(txtSaldoEfectivo.Text, txtSaldoCheques.Text)));

		//reportpa.Add(new ReportParameter("rp18", txtArqueoEfectivo.Text));
		//reportpa.Add(new ReportParameter("rp19", txtArqueCheques.Text));
		//reportpa.Add(new ReportParameter("rp20", suma(txtArqueoEfectivo.Text, txtArqueCheques.Text)));

		//reportpa.Add(new ReportParameter("rp21", txtDiferenciaEfectivo.Text));
		//reportpa.Add(new ReportParameter("rp22", txtDiferenciaCheques.Text));
		//reportpa.Add(new ReportParameter("rp23", suma(txtDiferenciaEfectivo.Text, txtDiferenciaCheques.Text)));

		//txtObserva.Text = ".";
		//reportpa.Add(new ReportParameter("rp24", txtObserva.Text));

		//reportpa.Add(new ReportParameter("rp25", txtSaldoEfectivo.Text));
		//reportpa.Add(new ReportParameter("rp26", txtSaldoCheques.Text));

		//ReportViewer1.LocalReport.SetParameters(reportpa);

		//dsCertficados ds = new dsCertficados();
		//DataTable dt = ds.Tables[3];//dtDesEfecArqueo
		//dt.Rows.Clear();

		//for (int i = 0; i < grdBilletes.Rows.Count; i++)
		//{
		//    TextBox txtb = (TextBox)grdBilletes.Rows[i].Cells[3].FindControl("txtCantidad");
		//    if (txtb.Text.Trim().Length != 0)
		//    {
		//        DataRow fila = dt.NewRow();
		//        fila["Denominacion"] = grdBilletes.Rows[i].Cells[1].Text;
		//        TextBox tx1 = (TextBox)grdBilletes.Rows[i].Cells[3].FindControl("txtCantidad");
		//        fila["Cantidad"] = tx1.Text;
		//        tx1 = (TextBox)grdBilletes.Rows[i].Cells[2].FindControl("TextBox1");
		//        fila["Valor"] = tx1.Text;
		//        dt.Rows.Add(fila);
		//    }
		//}

		//ReportDataSource rp = new ReportDataSource("DataSet1", dt);
		//ReportViewer1.LocalReport.DataSources.Add(rp);

		//DataTable dt1 = ds.Tables[4];//dtDesCheqArqueo
		//dt1.Rows.Clear();

		//for (int i = 0; i < grdChequesD.Rows.Count; i++)
		//{
		//    DataRow fila = dt1.NewRow();
		//    fila["Nombre_del_Banco"] = grdChequesD.Rows[i].Cells[1].Text;
		//    fila["Nro_Cheque"] = grdChequesD.Rows[i].Cells[2].Text;
		//    fila["Nro_Cuenta"] = grdChequesD.Rows[i].Cells[3].Text;
		//    fila["Valor"] = grdChequesD.Rows[i].Cells[5].Text;
		//    dt1.Rows.Add(fila);
		//}
		//ReportDataSource rp1 = new ReportDataSource("DataSet2", dt1);
		//ReportViewer1.LocalReport.DataSources.Add(rp1);
		//ReportViewer1.LocalReport.Refresh();
	}

	protected void Button1_Click(object sender, EventArgs e)
	{//aqui se cargan los datos de recuperacion de busqueda

		objUsario objUse = (objUsario)Session["usuarios"];
		objGeneral objGen = (objGeneral)Session["servidor"];
		string cred, deb, cheq, sCheq, sEfe, sArche, sArqefe, seDChe, seDEfe, sFecc, sApCh, sApEfe;

		try
		{
			r2d2 r = new r2d2();
			List<string> S = r.sith(txtNumCierre.Text);
			string feche, numCierr, numMovi, numAperr;
			feche = S[0];
			numCierr = S[1];
			numMovi = S[2];
			numAperr = S[3];

			txtFechaFix.Text = feche;
			txtNumCierre.Text = numCierr;
			//aperBuscaImprime.Text = numAperr;
			txtNumApertura.Text = numAperr;

			DataSet dt1 = (new clsInformacion(objGen)).devuelveChequesBCierre(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodSuc, objUse.SCodAge, numMovi,
				out cred, out deb, out cheq, out sError);
			if (sError.Length != 0)
			{
				
				(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR CHEQUES CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
				if (sMensajeErrorAUDI.Length == 0)
				{
					OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR CHEQUES CIERRE");
					return;
				}
				else
				{
					OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
					return;
				}
			}

			txtTotalIngresos.Text = r.solo(cred, ".");
			txtTotalEgresos.Text = r.solo(deb, ".");
			txtTotalCheques.Text = r.solo(cheq, ".");

			grdChequesD.DataSource = dt1.Tables[0];
			grdChequesD.DataBind();

			bool b = (new clsInformacion(objGen)).devuelveTotalesBCierre(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodigoUser, txtFechaFix.Text, numMovi, cheq,
				out sApCh, out sApEfe, out sCheq, out sEfe, out sArqefe, out sArche, out seDEfe, out seDChe, out sFecc, out sError);

			if (b)
			{
				txtAperCheque.Text = r.solo(sApEfe, ".");
				txtAperEfectivo.Text = r.solo(sApCh, ".");
				txtSaldoCheques.Text = r.solo(sCheq, ".");
				txtSaldoEfectivo.Text = r.solo(sEfe, ".");
				txtArqueCheques.Text = r.solo(sArche, ".");
				txtArqueoEfectivo.Text = r.solo(sArqefe, ".");
				txtDiferenciaEfectivo.Text = r.solo(seDEfe, ".");
				txtDiferenciaCheques.Text = r.solo(seDChe, ".");
				sFecc = Convert.ToString(Convert.ToDateTime(sFecc).ToString("dd/MM/yyyy HH:mm:ss"));
				txtFechaFix.Text = sFecc;
				cmdReimprimir.Visible = true;
				btnImpTransacUsr.Enabled = true;
			}
			else
			{
				(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
				if (sMensajeErrorAUDI.Length == 0)
				{
					OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR CIERRE");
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
		
			(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR CIERRE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
			if (sMensajeErrorAUDI.Length == 0)
			{
				OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR CIERRE");
				return;
			}
			else
			{
				OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
				return;
			}
		}
	}

	void omb_SI1ButtonPressed(object sender, EventArgs args)
	{//LOGICA DE IMPRESIÓN AQUÍ
		objUsario obj = (objUsario)Session["usuarios"];

		objUsario objUse = (objUsario)Session["usuarios"];
		objGeneral objGen = (objGeneral)Session["servidor"];
		try
		{
			//DataSet ds = (new clsInformacion(objGen)).p_imprime_cierre_caja_n("84904", "828", objUse.SCodigoEmp, txtMoneda0.Text, out sError);
			DataSet ds = (new clsInformacion(objGen)).p_imprime_cierre_caja_n(txtNumCierre.Text, objUse.SCodigoUser, objUse.SCodigoEmp, txtMoneda0.Text, out sError);
			if (sError.ToString().Length == 0)
			{
				if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
				{
					#region impresora TMU950
					string s = "";
					string sValor;

					List<string> L = new List<string>();
					sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "            " + objUse.SNomEmp.ToString();
					L.Add(sValor);


					s = "CIERRE CAJA #: " + txtNumCierre.Text + " Nro.Sec: " + ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO_OT_CIERRE"].ToString() + "  Nro Aper: " + txtNumApertura.Text;
					L.Add(s);
					s = " Cajero(a): " + ds.Tables[0].Rows[0]["NOMBRE_USUARIO"].ToString() + " Oficina: " + ds.Tables[0].Rows[0]["SUCURSAL"].ToString();
					L.Add(s);
					s = " Fecha Aper: " + ds.Tables[0].Rows[0]["FECHA_APERTURA"].ToString() + "  Fecha Imp: " + System.DateTime.Now.ToShortDateString();
					L.Add(s);

					try
					{
						s = " Desglose de Cheques ";
						L.Add(s);
						s = " ----------------------------------------------------------------------------------";
						L.Add(s);
						s = "                                 Efectivo     Cheque        Tar.Cred.        Total";
						L.Add(s);
						s = " -----------------------------------------------------------------------------------";
						L.Add(s);

						s = " Saldo inicial              " + ds.Tables[0].Rows[0]["APERTURA_EFECTIVO"].ToString().PadRight(13) +
															 ds.Tables[0].Rows[0]["APERTURA_CHEQUES"].ToString().PadRight(31) +
															 ds.Tables[0].Rows[0]["TOTAL_APERTURA"].ToString().PadRight(5);
						L.Add(s);
						//        s = "";
						//      L.Add(s);
					}
					catch { }

					try
					{
						s = " INGRESOS ";
						L.Add(s);
						s = " ----------------------------------------------------------------------------------";
						L.Add(s);
						for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
						{
							s = " " + ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString() + " " +
									  ds.Tables[1].Rows[i]["CONCEPTO_TRANSA"].ToString().PadRight(25) +
									  ds.Tables[1].Rows[i]["EFECTIVO"].ToString().PadRight(13) +
									  ds.Tables[1].Rows[i]["CHEQUES"].ToString().PadRight(15) +
									  ds.Tables[1].Rows[i]["TOTAL_TARJETAS_CRED"].ToString().PadRight(16) +
									  ds.Tables[1].Rows[i]["CANTIDAD"].ToString().PadRight(13);
							L.Add(s);
						}
						s = " Total ingresos             " + ds.Tables[0].Rows[0]["TOTAL_INGRESOS_EFEC"].ToString().PadRight(13) +
															 ds.Tables[0].Rows[0]["TOTAL_INGRESOS_CHEQ"].ToString().PadRight(15) +
															 ds.Tables[0].Rows[0]["TOTAL_TARJETAS_CRED"].ToString().PadRight(11) +
															 ds.Tables[0].Rows[0]["TOTAL_INGRESOS"].ToString().PadRight(13);
						L.Add(s);
						s = " ----------------------------------------------------------------------------------";
						L.Add(s);
						//              s = "";
						//              L.Add(s);
					}
					catch { }

					s = " EGRESOS ";
					L.Add(s);
					s = " ----------------------------------------------------------------------------------";
					L.Add(s);
					for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
					{
						s = " " + ds.Tables[2].Rows[i]["CODIGO_CONCEPTO"].ToString() + " " +
								  ds.Tables[2].Rows[i]["CONCEPTO_TRANSA"].ToString().PadRight(25) +
								  ds.Tables[2].Rows[i]["EFECTIVO"].ToString().PadRight(26) + //--13
								  ds.Tables[2].Rows[i]["CHEQUES"].ToString().PadRight(13) +
								  ds.Tables[2].Rows[i]["CANTIDAD"].ToString().PadRight(13);
						L.Add(s);
					}
					s = " Total egresos              " + ds.Tables[0].Rows[0]["TOTAL_EGRESOS_EFEC"].ToString().PadRight(13) +
														 ds.Tables[0].Rows[0]["TOTAL_EGRESOS_CHEQ"].ToString().PadRight(26) + //--13
														 ds.Tables[0].Rows[0]["TOTAL_EGRESOS"].ToString().PadRight(13);
					L.Add(s);
					s = " ----------------------------------------------------------------------------------";
					L.Add(s);
					//          s = "";
					//          L.Add(s);
					try
					{

						s = " Saldo de Caja              " + ds.Tables[0].Rows[0]["SALDO_CAJA_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["SALDO_CAJA_CHEQUE"].ToString().PadRight(26) + ds.Tables[0].Rows[0]["TOTAL_SALDO_CAJA"].ToString().PadRight(13);
						L.Add(s);
						s = " Saldo Arqueo Fisico        " + ds.Tables[0].Rows[0]["ARQUEO_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["ARQUEO_CHEQUES"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["TOTAL_ARQUEO"].ToString().PadRight(13);
						L.Add(s);

						s = " Saldo Tarjetas de Credito  " + ds.Tables[0].Rows[0]["TOTAL_TARJETAS_CRED"].ToString().PadLeft(33);
						L.Add(s);

						s = " Sobrante Faltante          " + ds.Tables[0].Rows[0]["DIFERENCIA_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["DIFERENCIA_CHEQUE"].ToString();
						L.Add(s);

						s = "";
						L.Add(s);
						s = "";
						L.Add(s);
					}
					catch { }
					s = "        --------------------       ----------------------";
					L.Add(s);
					s = "            Elaborado                    Revisado";
					L.Add(s);
					//            s = "";
					//            L.Add(s);

					s = " Observaciones: " + txtObserva.Text;
					L.Add(s);
					s = "";
					L.Add(s);

					try
					{
						s = " DESGLOSE EFECTIVO ARQUEO";
						L.Add(s);
						s = " -----------------------------------------";
						L.Add(s);
						s = " BILLETES     Cantidad      Valor";
						L.Add(s);
						s = " -----------------------------------------";
						L.Add(s);
						for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
						{
							// s = ds.Tables[3].Rows[i]["DENOMINACION"].ToString() + "                                    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13);
							if (ds.Tables[3].Rows[i]["DENOMINACION"].ToString().Equals("BILLETES"))
							{
								s = "    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(11) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["TOTAL"].ToString().PadRight(13);
								L.Add(s);
							}
						}
						s = " -----------------------------------------";
						L.Add(s);
						s = " MONEDAS    Cantidad         Valor";
						L.Add(s);
						s = " -----------------------------------------";
						L.Add(s);
						for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
						{
							if (ds.Tables[3].Rows[i]["DENOMINACION"].ToString().Equals("MONEDAS"))
							{
								s = "    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(11) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["TOTAL"].ToString().PadRight(13);
								L.Add(s);
							}
						}

						s = " Total Arqueo Efectivo:    " + ds.Tables[0].Rows[0]["ARQUEO_EFECTIVO"].ToString().PadRight(13);
						L.Add(s);
						s = "";
						L.Add(s);
					}
					catch { }
					int j = 1;
					try
					{
						for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
						{
							if (i == 0)
							{
								j = 0;
								s = " DESGLOSE CHEQUES ARQUEO";
								L.Add(s);
								s = " -----------------------------------------------------------";
								L.Add(s);
								s = " Nombre del Banco                Valor       #Cheque       #Cuenta";
								L.Add(s);
								s = " -----------------------------------------------------------";
								L.Add(s);

							}

							s = " " + ds.Tables[4].Rows[i]["NOMBRE_BANCO"].ToString().PadRight(32) + ds.Tables[4].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[4].Rows[i]["NUMERO_CHEQUE"].ToString().PadRight(13) + ds.Tables[4].Rows[i]["NUMERO_CUENTA"].ToString().PadRight(13);
							L.Add(s);
						}
						if (j == 0)
						{
							s = " Total Arqueo Cheques: " + ds.Tables[0].Rows[0]["ARQUEO_CHEQUES"].ToString().PadRight(13);
							L.Add(s);
							s = "";
						}
					}
					catch { }

					L.Add(s);
					s = "";
					L.Add(s);

					s = "           ----------------------        ----------------------";
					L.Add(s);
					s = "                Elaborado                      Revisado";
					L.Add(s);

					s = chr(27) + chr(64);
					L.Add(s);
					s = chr(27) + chr(33) + chr(0);
					L.Add(s);

					agregarTexto(L);
					#endregion
				}
				else
				{
					#region diferente impresora TMU950
					try
					{
						string s = "";
						string sValor;
						int aux = 1;

						List<string> L = new List<string>();
						List<string> auxL = new List<string>();

						sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "            " + objUse.SNomEmp.ToString();
						L.Add(sValor);


						s = "       CIERRE DE CAJA #: " + txtNumCierre.Text + "   Nro.Secuencia: " + ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO_OT_CIERRE"].ToString();
						L.Add(s);
						s = " Cajero(a): " + ds.Tables[0].Rows[0]["NOMBRE_USUARIO"].ToString() + "  Oficina: " + ds.Tables[0].Rows[0]["SUCURSAL"].ToString() + " - " + objUse.SNomAge;
						L.Add(s);
						s = " Fecha Apertura: " + ds.Tables[0].Rows[0]["FECHA_APERTURA"].ToString() + "  Fecha Impresion: " + System.DateTime.Now.ToShortDateString();
						L.Add(s);
						s = " Moneda: " + cmbMoneda.SelectedItem.ToString() + "  Numero Apertura: " + txtNumApertura.Text;
						L.Add(s);
						//          s = ;
						//          L.Add(s);

						try
						{
							s = " Desglose de Cheques ";
							L.Add(s);
							s = " ----------------------------------------------------------------------------------";
							L.Add(s);
							s = "                                 Efectivo     Cheque        Tarj.Cred.        Total";
							L.Add(s);
							s = " -----------------------------------------------------------------------------------";
							L.Add(s);

							s = " Saldo inicial                     " + ds.Tables[0].Rows[0]["APERTURA_EFECTIVO"].ToString().PadRight(13) +
																		ds.Tables[0].Rows[0]["APERTURA_CHEQUES"].ToString().PadRight(31) +
																		ds.Tables[0].Rows[0]["TOTAL_APERTURA"].ToString().PadRight(5);
							L.Add(s);
							//        s = "";
							//      L.Add(s);
						}
						catch { }

						try
						{
							s = " INGRESOS ";
							L.Add(s);
							s = " ----------------------------------------------------------------------------------";
							L.Add(s);
							for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
							{
								s = " " + ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString() + " " +
										  ds.Tables[1].Rows[i]["CONCEPTO_TRANSA"].ToString().PadRight(32) +
										  ds.Tables[1].Rows[i]["EFECTIVO"].ToString().PadRight(13) +
										  ds.Tables[1].Rows[i]["CHEQUES"].ToString().PadRight(15) +
										  ds.Tables[1].Rows[i]["TOTAL_TARJETAS_CRED"].ToString().PadRight(16) +
										  ds.Tables[1].Rows[i]["CANTIDAD"].ToString().PadRight(5);
								L.Add(s);
							}
							s = " Total ingresos                    " + ds.Tables[0].Rows[0]["TOTAL_INGRESOS_EFEC"].ToString().PadRight(13) +
																		ds.Tables[0].Rows[0]["TOTAL_INGRESOS_CHEQ"].ToString().PadRight(15) +
																		ds.Tables[0].Rows[0]["TOTAL_TARJETAS_CRED"].ToString().PadRight(11) +
																		ds.Tables[0].Rows[0]["TOTAL_INGRESOS"].ToString().PadRight(13);
							L.Add(s);
							s = " ----------------------------------------------------------------------------------";
							L.Add(s);
							//              s = "";
							//              L.Add(s);
						}
						catch { }

						s = " EGRESOS ";
						L.Add(s);
						s = " ----------------------------------------------------------------------------------";
						L.Add(s);
						for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
						{
							s = " " + ds.Tables[2].Rows[i]["CODIGO_CONCEPTO"].ToString() + " " +
									  ds.Tables[2].Rows[i]["CONCEPTO_TRANSA"].ToString().PadRight(32) +
									  ds.Tables[2].Rows[i]["EFECTIVO"].ToString().PadRight(13) +
									  ds.Tables[2].Rows[i]["CHEQUES"].ToString().PadRight(26) +
									  ds.Tables[2].Rows[i]["CANTIDAD"].ToString().PadRight(13);
							L.Add(s);
						}
						s = " Total egresos                     " + ds.Tables[0].Rows[0]["TOTAL_EGRESOS_EFEC"].ToString().PadRight(13) +
																	ds.Tables[0].Rows[0]["TOTAL_EGRESOS_CHEQ"].ToString().PadRight(26) +
																	ds.Tables[0].Rows[0]["TOTAL_EGRESOS"].ToString().PadRight(13);
						L.Add(s);
						s = " ----------------------------------------------------------------------------------";
						L.Add(s);
						//          s = "";
						//          L.Add(s);
						try
						{

							s = " Saldo de Caja                     " + ds.Tables[0].Rows[0]["SALDO_CAJA_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["SALDO_CAJA_CHEQUE"].ToString().PadRight(26) + ds.Tables[0].Rows[0]["TOTAL_SALDO_CAJA"].ToString().PadRight(13);
							L.Add(s);

							s = " Saldo Arqueo Fisico               " + ds.Tables[0].Rows[0]["ARQUEO_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["ARQUEO_CHEQUES"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["TOTAL_ARQUEO"].ToString().PadRight(13);
							L.Add(s);

							s = " Saldo Tarjetas de Credito         " + ds.Tables[0].Rows[0]["TOTAL_TARJETAS_CRED"].ToString().PadLeft(33);
							L.Add(s);

							s = " Sobrante Faltante                 " + ds.Tables[0].Rows[0]["DIFERENCIA_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["DIFERENCIA_CHEQUE"].ToString();
							L.Add(s);
							s = "";
							L.Add(s);
							s = "";
							L.Add(s);
						}
						catch { }
						s = "          --------------------       ----------------------";
						L.Add(s);
						s = "              Elaborado                    Revisado";
						L.Add(s);
						//            s = "";
						//            L.Add(s);

						s = " Observaciones: " + txtObserva.Text;
						L.Add(s);
						s = "";
						L.Add(s);

						//---para expulsar la hoja--
						/*s = chr(27) + chr(64);
						L.Add(s);
						s = chr(27) + chr(33) + chr(0);
						L.Add(s);

						//----agregamos el encabezado para imprimir en una nueva hoja---
						s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);
						L.Add(s);*/

						try
						{
							s = " DESGLOSE EFECTIVO ARQUEO";
							L.Add(s);
							s = " -----------------------------------------";
							L.Add(s);
							s = " BILLETES     Cantidad      Valor";
							L.Add(s);
							s = " -----------------------------------------";
							L.Add(s);
							for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
							{
								// s = ds.Tables[3].Rows[i]["DENOMINACION"].ToString() + "                                    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13);
								if (ds.Tables[3].Rows[i]["DENOMINACION"].ToString().Equals("BILLETES"))
								{
									s = "    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(11) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["TOTAL"].ToString().PadRight(13);
									L.Add(s);
								}
							}
							s = " -----------------------------------------";
							L.Add(s);
							s = " MONEDAS    Cantidad         Valor";
							L.Add(s);
							s = " -----------------------------------------";
							L.Add(s);
							for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
							{
								if (ds.Tables[3].Rows[i]["DENOMINACION"].ToString().Equals("MONEDAS"))
								{
									s = "    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(11) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["TOTAL"].ToString().PadRight(13);
									L.Add(s);
								}
							}

							s = " Total Arqueo Efectivo:    " + ds.Tables[0].Rows[0]["ARQUEO_EFECTIVO"].ToString().PadRight(13);
							L.Add(s);
							s = "";
							L.Add(s);
						}
						catch { }
						int j = 1;
						try
						{
							for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
							{
								if (i == 0)
								{
									j = 0;
									s = " DESGLOSE CHEQUES ARQUEO";
									L.Add(s);
									s = " ------------------------------------------------------------------";
									L.Add(s);
									s = " Nombre del Banco                Valor       #Cheque       #Cuenta";
									L.Add(s);
									s = " ------------------------------------------------------------------";
									L.Add(s);

								}

								s = " " + ds.Tables[4].Rows[i]["NOMBRE_BANCO"].ToString().PadRight(32) + ds.Tables[4].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[4].Rows[i]["NUMERO_CHEQUE"].ToString().PadRight(13) + ds.Tables[4].Rows[i]["NUMERO_CUENTA"].ToString().PadRight(13);
								L.Add(s);
							}
							if (j == 0)
							{
								s = " Total Arqueo Cheques: " + ds.Tables[0].Rows[0]["ARQUEO_CHEQUES"].ToString().PadRight(13);
								L.Add(s);
								s = "";
							}
						}
						catch { }

						L.Add(s);
						s = "";
						L.Add(s);

						s = "             ----------------------        ----------------------";
						L.Add(s);
						s = "                  Elaborado                      Revisado";
						L.Add(s);

						s = chr(27) + chr(64);
						L.Add(s);
						s = chr(27) + chr(33) + chr(0);
						L.Add(s);

						for (int i = 0; i < L.Count; i++)
						{
							s = L[i];
							auxL.Add(s);
							if (aux == 60)
							{
								//---para expulsar la hoja--
								s = chr(27) + chr(64);
								auxL.Add(s);
								s = chr(27) + chr(33) + chr(0);
								auxL.Add(s);

								//----agregamos el encabezado para imprimir en una nueva hoja---
								s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);
								auxL.Add(s);
								aux = 1;
							}

							aux++;
						}

						agregarTexto(auxL);
					}
					catch (Exception ex)
					{
						//OKMessageBox1.ShowMessage("" + ex);
					}
					#endregion
				}


			}
		}
		catch (Exception ex)
		{
			ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + ". " + sError + "');", true);
		}
	}


	void omb_NO1ButtonPressed(object sender, EventArgs args)
	{
		//DESEA EFECTUAR OTRA OPERACIÓN?
	}

	void omb_SI2ButtonPressed(object sender, EventArgs args)
	{
		Response.Redirect("aperturaCaja.aspx");
	}

	void omb_NO2ButtonPressed(object sender, EventArgs args)
	{
		//DESEA EFECTUAR OTRA OPERACIÓN?
	}

	void omb_SI3ButtonPressed(object sender, EventArgs args)
	{
		string sError = "";
		string sPError = "";
		try
		{

			string FechaActual = System.DateTime.Now.ToString("dd/MM/yyyy");

			if (Convert.ToDateTime(Convert.ToDateTime(txtFechaFix.Text).ToString("dd/MM/yyyy")) <= Convert.ToDateTime(FechaActual))
			{

				objUsario objUse = (objUsario)Session["usuarios"];
				objGeneral objGen = (objGeneral)Session["servidor"];

				// Control de Guias de Dposito Pendientes
				DataSet dtGuia = (new clsInformacion(objGen)).seleccionaChequesGuia(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, "1",
																				 objUse.SCodigoUser, System.DateTime.Now.ToString().Substring(0, 10), out sError);


				if (dtGuia.Tables[0].Rows.Count != 0)
				{
					OKMessageBox1.ShowMessage("Aun no ha Generado La Guía de Depósito de Hoy!");
					return;
				}

				//guarda detalles

				DataTable dtB = new DataTable();
				DataTable dtC = new DataTable();

				//Define the Columns
				dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
				dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
				for (int i = 0; i < grdBilletes.Rows.Count; i++)
				{
					string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
					string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
					if (sCantidad.Trim().Length != 0)
						dtB.Rows.Add(sCodigo, sCantidad);
				}
				//no se escoge

				DataSet dt1 = (new clsInformacion(objGen)).CargarChequesArqueo(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodSuc, objUse.SCodAge,
					txtFechaFix.Text, objUse.SCodigoUser, txtFechHora.Text, txtNumAperturah.Text, out sError);

				dtC = dt1.Tables[0];


				//CABECERA
				string sCodigoMovimiento, sDevNumeTransaccion;
				if (new clsTransaccion(objGen).GrabarCierreCaja(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text,
					txtFechaFix.Text, objUse.SCodigoUser, objUse.SNombreMaquina, txtNumApertura.Text,
					txtArqueoEfectivo.Text, txtArqueCheques.Text, txtObserva.Text, dtB, dtC, out sCodigoMovimiento, out sDevNumeTransaccion, out sPError, out sError))
				{
					if (sPError.Trim().Length == 0)
					{
						txtNumCierre.Text = sDevNumeTransaccion;
						cmdAceptarCierre.Enabled = false;
						btnImpTransacUsr.Enabled = true;
						//cmdBuscarCierre.Enabled = false;

						//cmdReimprimir.Enabled = false;
						lblMensaje.Text = "Guardado Exitoso";
						SINOMessageBox1.ShowMessage("El cierre se ha realizado correctamente, ¿Desea imprimir?");

					}
					else
					{
						(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VERIFICAR CIERRE", sPError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
						if (sMensajeErrorAUDI.Length == 0)
						{
							OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VERIFICAR CIERRE");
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
					
					(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
					if (sMensajeErrorAUDI.Length == 0)
					{
						OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CIERRE");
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
				OKMessageBox1.ShowMessage("Fecha no válida.", "Atención");

		}
		catch (Exception ex)
		{
			//OKMessageBox1.ShowMessage("Revise la información colocada en los campos." + sError + "." + sPError + "" + ex, "Exception : GUARDAR CIERRE");

			(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CIERRE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
			if (sMensajeErrorAUDI.Length == 0)
			{
				OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CIERRE");
				return;
			}
			else
			{
				OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
				return;
			}
		}
	}


	void omb_NO3ButtonPressed(object sender, EventArgs args)
	{
		//DESEA EFECTUAR OTRA OPERACIÓN?
	}


	protected void cmdReimprimir_Click(object sender, EventArgs e)
	{//reimprime cierre mostrado
	 //SINOMessageBox1.ShowMessage("¿Re-imprimir este cierre?");
		omb_SI1ButtonPressed(null, null);
	}

	protected void lnkbaja_Click(object sender, EventArgs e)
	{
		Response.Redirect("wcpp20-installer.exe");
	}
	private string chr(int n)
	{
		char character = (char)n;
		string text = character.ToString();
		return text;
	}

	protected void btnImpCierre_Click(object sender, EventArgs e)
	{
		objUsario objUse = (objUsario)Session["usuarios"];
		objGeneral objGen = (objGeneral)Session["servidor"];
		clsTexto t = new clsTexto();
		try
		{
			DataSet ds = (new clsInformacion(objGen)).ImpCierreCajaProvisional(objUse.SCodigoUser, objUse.SCodigoEmp, txtMoneda0.Text, out sError);
			if (sError.ToString().Length == 0)
			{
				if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
				{
					#region impresora TMU950
					try
					{
						string s = "";
						string sValor;

						List<string> L = new List<string>();
						sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "            " + objUse.SNomEmp.ToString();
						L.Add(sValor);

						s = "CIERRE CAJA #: " + txtNumCierre.Text + " Nro.Sec: " + ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO_OT_CIERRE"].ToString() + "  Nro Aper: " + txtNumApertura.Text;
						L.Add(s);
						s = " Cajero(a): " + ds.Tables[0].Rows[0]["NOMBRE_USUARIO"].ToString() + " Oficina: " + ds.Tables[0].Rows[0]["SUCURSAL"].ToString();
						L.Add(s);
						s = " Fecha Aper: " + ds.Tables[0].Rows[0]["FECHA_APERTURA"].ToString() + "  Fecha Imp: " + System.DateTime.Now.ToShortDateString();
						L.Add(s);
						//s = "  Nro Aper: " + txtNumApertura.Text;
						//L.Add(s);

						try
						{
							try
							{
								s = " Desglose de Cheques ";
								L.Add(s);
								s = " ---------------------------------------------------------------------------------";
								L.Add(s);
								s = "                          Efectivo     Cheque        Tarjetas Cred.        Total";
								L.Add(s);
								s = " ----------------------------------------------------------------------------------";
								L.Add(s);

								s = " Saldo inicial              " + ds.Tables[0].Rows[0]["APERTURA_EFECTIVO"].ToString().PadRight(13) +
																	 ds.Tables[0].Rows[0]["APERTURA_CHEQUES"].ToString().PadRight(31) +
																	 ds.Tables[0].Rows[0]["TOTAL_APERTURA"].ToString().PadRight(5);
								L.Add(s);
								//        s = "";
								//      L.Add(s);
							}
							catch { }



							try
							{
								s = " INGRESOS ";
								L.Add(s);
								s = " ----------------------------------------------------------------------------------";
								L.Add(s);
								for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
								{
									s = " " + ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString() + " " +
											  ds.Tables[1].Rows[i]["CONCEPTO_TRANSA"].ToString().PadRight(25) +
											  ds.Tables[1].Rows[i]["EFECTIVO"].ToString().PadRight(13) +
											  ds.Tables[1].Rows[i]["CHEQUES"].ToString().PadRight(15) +
											  ds.Tables[1].Rows[i]["TOTAL_TARJETAS_CRED"].ToString().PadRight(16) +
											  ds.Tables[1].Rows[i]["CANTIDAD"].ToString().PadRight(13);
									L.Add(s);
								}
								s = " Total ingresos             " + ds.Tables[0].Rows[0]["TOTAL_INGRESOS_EFEC"].ToString().PadRight(13) +
																	 ds.Tables[0].Rows[0]["TOTAL_INGRESOS_CHEQ"].ToString().PadRight(15) +
																	 ds.Tables[0].Rows[0]["TOTAL_TARJETAS_CRED"].ToString().PadRight(11) +
																	 ds.Tables[0].Rows[0]["TOTAL_INGRESOS"].ToString().PadRight(13);
								L.Add(s);
								s = " ----------------------------------------------------------------------------------";
								L.Add(s);
								//              s = "";
								//              L.Add(s);
							}
							catch (Exception ex) { }


							try
							{
								s = " EGRESOS ";
								L.Add(s);
								s = " ----------------------------------------------------------------------------------";
								L.Add(s);
								for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
								{
									s = " " + ds.Tables[2].Rows[i]["CODIGO_CONCEPTO"].ToString() + " " +
											  ds.Tables[2].Rows[i]["CONCEPTO_TRANSA"].ToString().PadRight(25) +
											  ds.Tables[2].Rows[i]["EFECTIVO"].ToString().PadRight(13) +
											  ds.Tables[2].Rows[i]["CHEQUES"].ToString().PadRight(26) +//--13 
											  ds.Tables[2].Rows[i]["CANTIDAD"].ToString().PadRight(13);
									L.Add(s);
								}
								s = " Total egresos              " + ds.Tables[0].Rows[0]["TOTAL_EGRESOS_EFEC"].ToString().PadRight(13) +
																	 ds.Tables[0].Rows[0]["TOTAL_EGRESOS_CHEQ"].ToString().PadRight(26) + //--13 
																	 ds.Tables[0].Rows[0]["TOTAL_EGRESOS"].ToString().PadRight(13);
								L.Add(s);
								s = " ----------------------------------------------------------------------------------";
								L.Add(s);
							}
							catch { }


							try
							{
								decimal AE, AC, total = 0, dif = 0;
								AE = decimal.Parse(txtArqueoEfectivo.Text.ToString());
								AC = decimal.Parse(txtArqueCheques.Text.ToString());
								dif = decimal.Parse(txtArqueoEfectivo.Text.ToString()) - decimal.Parse(txtDiferenciaEfectivo.Text.ToString());
								total = AE + AC;
								s = " Saldo de Caja              " + txtAperEfectivo.Text.PadRight(13) + txtAperCheque.Text.PadRight(26);//ds.Tables[0].Rows[0]["SALDO_CAJA_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["SALDO_CAJA_CHEQUE"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["TOTAL_SALDO_CAJA"].ToString().PadRight(13);
								L.Add(s);

								s = " Saldo Arqueo Fisico        " + txtArqueoEfectivo.Text.PadRight(13) + txtArqueCheques.Text.PadRight(13) + total.ToString().PadRight(13);//ds.Tables[0].Rows[0]["ARQUEO_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["ARQUEO_CHEQUES"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["TOTAL_ARQUEO"].ToString().PadRight(13);
								L.Add(s);

								s = " Saldo Tarjetas de Credito  " + ds.Tables[0].Rows[0]["TOTAL_TARJETAS_CRED"].ToString().PadLeft(33);
								L.Add(s);

								s = " Sobrante Faltante          " + dif.ToString().PadRight(13) + txtDiferenciaCheques.Text.PadRight(13);//ds.Tables[0].Rows[0]["DIFERENCIA_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["DIFERENCIA_CHEQUE"].ToString();
								L.Add(s);
								s = "";
								L.Add(s);
								s = "";
								L.Add(s);
							}
							catch { }


							s = "        --------------------       ----------------------";
							L.Add(s);
							s = "            Elaborado                    Revisado";
							L.Add(s);
							//            s = "";
							//            L.Add(s);

							s = " Observaciones: " + txtObserva.Text;
							L.Add(s);
							s = "";
							L.Add(s);



							try
							{
								s = " DESGLOSE EFECTIVO ARQUEO";
								L.Add(s);
								s = " -----------------------------------------";
								L.Add(s);
								s = " BILLETES     Cantidad      Valor";
								L.Add(s);
								s = " -----------------------------------------";
								L.Add(s);
								/*for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
								{
									// s = ds.Tables[3].Rows[i]["DENOMINACION"].ToString() + "                                    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13);
									if (ds.Tables[3].Rows[i]["DENOMINACION"].ToString().Equals("BILLETES"))
									{
										s = "    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(11) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["TOTAL"].ToString().PadRight(13);
										L.Add(s);
									}
								}*/

								for (int i = 0; i < grdBilletes.Rows.Count; i++)
								{
									if (((TextBox)grdBilletes.Rows[i].Cells[3].FindControl("txtCantidad")).Text.Length != 0 && int.Parse(((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text.ToString()) <= 6)//&& 
									{
										//string total = ((TextBox)grdBilletes.Rows[i].FindControl("txtTotal0")).Text;
										s = "    " + ((TextBox)grdBilletes.Rows[i].FindControl("TextBox1")).Text.PadRight(11) +
													 ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text.PadRight(13) +
													 ((TextBox)grdBilletes.Rows[i].FindControl("txtTotal0")).Text.ToString();
										L.Add(s);
									}
								}
								s = " -----------------------------------------";
								L.Add(s);
								s = " MONEDAS    Cantidad         Valor";
								L.Add(s);
								s = " -----------------------------------------";
								L.Add(s);
								for (int i = 0; i < grdBilletes.Rows.Count; i++)//ds.Tables[3].Rows.Count
								{
									/*if (ds.Tables[3].Rows[i]["DENOMINACION"].ToString().Equals("MONEDAS"))
									{
										s = "    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(11) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["TOTAL"].ToString().PadRight(13);
										L.Add(s);
									}*/
									if (((TextBox)grdBilletes.Rows[i].Cells[3].FindControl("txtCantidad")).Text.Length != 0 && int.Parse(((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text.ToString()) >= 7)
									{
										s = "    " + ((TextBox)grdBilletes.Rows[i].FindControl("TextBox1")).Text.PadRight(11) +
													 ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text.PadRight(13) +
													 ((TextBox)grdBilletes.Rows[i].FindControl("txtTotal0")).Text.ToString();
										L.Add(s);
									}

								}

								s = " Total Arqueo Efectivo:    " + txtArqueoEfectivo.Text.PadRight(13);//+ ds.Tables[0].Rows[0]["ARQUEO_EFECTIVO"].ToString().PadRight(13);
								L.Add(s);
								s = "";
								L.Add(s);
							}
							catch { }



							int j = 1;
							try
							{
								for (int i = 0; i < grdChequesD.Rows.Count; i++)//ds.Tables[4].Rows.Count
								{
									if (i == 0)
									{
										j = 0;
										s = " DESGLOSE CHEQUES ARQUEO";
										L.Add(s);
										s = " ------------------------------------------------------------------";
										L.Add(s);
										s = " Nombre del Banco                Valor       #Cheque       #Cuenta";
										L.Add(s);
										s = " ------------------------------------------------------------------";
										L.Add(s);

									}

									s = " " + t.igualaDer(grdChequesD.Rows[i].Cells[1].Text, 40) +
										" " + t.igualaDer(grdChequesD.Rows[i].Cells[5].Text, 15) +
										" " + t.igualaDer(grdChequesD.Rows[i].Cells[2].Text, 15)
											 + t.igualaDer(grdChequesD.Rows[i].Cells[3].Text, 15);

									L.Add(s);

								}
								if (j == 0)
								{
									s = " Total Arqueo Cheques: " + txtArqueCheques.Text.PadRight(13);//+ ds.Tables[0].Rows[0]["ARQUEO_CHEQUES"].ToString().PadRight(13);
									L.Add(s);
									s = "";
								}
							}
							catch { }

							L.Add(s);
							s = "";
							L.Add(s);

							s = "           ----------------------        ----------------------";
							L.Add(s);
							s = "                Elaborado                      Revisado";
							L.Add(s);

							s = chr(27) + chr(64);
							L.Add(s);
							s = chr(27) + chr(33) + chr(0);
							L.Add(s);

							//agregarTexto(L);
							//   agregarTexto1(L, chkImp.Checked);
							agregarTexto1(L, CheckImpDir.Checked);


						}
						catch { }


					}
					catch (Exception ex)
					{
						//OKMessageBox1.ShowMessage("" + ex);
					}
					#endregion
				}
				else
				{
					#region DIFERENTE IMPRESORA DE TMU950
					try
					{
						string s = "";
						string sValor;

						List<string> L = new List<string>();
						sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "            " + objUse.SNomEmp.ToString();
						L.Add(sValor);


						s = "       CIERRE DE CAJA #: " + txtNumCierre.Text + "   Nro.Secuencia: " + ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO_OT_CIERRE"].ToString();
						L.Add(s);
						s = " Cajero(a): " + ds.Tables[0].Rows[0]["NOMBRE_USUARIO"].ToString() + "  Oficina: " + ds.Tables[0].Rows[0]["SUCURSAL"].ToString() + " - " + objUse.SNomAge;
						L.Add(s);
						s = " Fecha Apertura: " + ds.Tables[0].Rows[0]["FECHA_APERTURA"].ToString() + "  Fecha Impresion: " + System.DateTime.Now.ToShortDateString();
						L.Add(s);
						s = " Moneda: " + cmbMoneda.SelectedItem.ToString() + "  Numero Apertura: " + txtNumApertura.Text;
						L.Add(s);

						try
						{
							try
							{
								s = " Desglose de Cheques ";
								L.Add(s);
								s = " ----------------------------------------------------------------------------------------";
								L.Add(s);
								s = "                                 Efectivo     Cheque        Tarjetas Cred.        Total";
								L.Add(s);
								s = " -----------------------------------------------------------------------------------------";
								L.Add(s);

								s = " Saldo inicial                     " + ds.Tables[0].Rows[0]["APERTURA_EFECTIVO"].ToString().PadRight(13) +
																			ds.Tables[0].Rows[0]["APERTURA_CHEQUES"].ToString().PadRight(31) +
																			ds.Tables[0].Rows[0]["TOTAL_APERTURA"].ToString().PadRight(5);
								L.Add(s);
								//        s = "";
								//      L.Add(s);
							}
							catch { }



							try
							{
								s = " INGRESOS ";
								L.Add(s);
								s = " -----------------------------------------------------------------------------------------";
								L.Add(s);
								for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
								{
									s = " " + ds.Tables[1].Rows[i]["CODIGO_CONCEPTO"].ToString() + " " +
											  ds.Tables[1].Rows[i]["CONCEPTO_TRANSA"].ToString().PadRight(32) +
											  ds.Tables[1].Rows[i]["EFECTIVO"].ToString().PadRight(13) +
											  ds.Tables[1].Rows[i]["CHEQUES"].ToString().PadRight(15) +
											  ds.Tables[1].Rows[i]["TOTAL_TARJETAS_CRED"].ToString().PadRight(16) +
											  ds.Tables[1].Rows[i]["CANTIDAD"].ToString().PadRight(13);
									L.Add(s);
								}
								s = " Total ingresos                    " + ds.Tables[0].Rows[0]["TOTAL_INGRESOS_EFEC"].ToString().PadRight(13) +
																			ds.Tables[0].Rows[0]["TOTAL_INGRESOS_CHEQ"].ToString().PadRight(15) +
																			ds.Tables[0].Rows[0]["TOTAL_TARJETAS_CRED"].ToString().PadRight(11) +
																			ds.Tables[0].Rows[0]["TOTAL_INGRESOS"].ToString().PadRight(13);
								L.Add(s);
								s = " -----------------------------------------------------------------------------------------";
								L.Add(s);
								//              s = "";
								//              L.Add(s);
							}
							catch { }


							try
							{
								s = " EGRESOS ";
								L.Add(s);
								s = " -----------------------------------------------------------------------------------------";
								L.Add(s);
								for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
								{
									s = " " + ds.Tables[2].Rows[i]["CODIGO_CONCEPTO"].ToString() + " " +
											  ds.Tables[2].Rows[i]["CONCEPTO_TRANSA"].ToString().PadRight(32) +
											  ds.Tables[2].Rows[i]["EFECTIVO"].ToString().PadRight(13) +
											  ds.Tables[2].Rows[i]["CHEQUES"].ToString().PadRight(26) +//--13 
											  ds.Tables[2].Rows[i]["CANTIDAD"].ToString().PadRight(13);
									L.Add(s);
								}
								s = " Total egresos                     " + ds.Tables[0].Rows[0]["TOTAL_EGRESOS_EFEC"].ToString().PadRight(13) +
																			ds.Tables[0].Rows[0]["TOTAL_EGRESOS_CHEQ"].ToString().PadRight(26) + //--26 
																			ds.Tables[0].Rows[0]["TOTAL_EGRESOS"].ToString().PadRight(13);
								L.Add(s);
								s = " -----------------------------------------------------------------------------------------";
								L.Add(s);
							}
							catch { }


							try
							{
								decimal AE, AC, total = 0, dif = 0;
								AE = decimal.Parse(txtArqueoEfectivo.Text.ToString());
								AC = decimal.Parse(txtArqueCheques.Text.ToString());
								dif = decimal.Parse(txtArqueoEfectivo.Text.ToString()) - decimal.Parse(txtDiferenciaEfectivo.Text.ToString());
								total = AE + AC;
								s = " Saldo de Caja                     " + txtAperEfectivo.Text.PadRight(13) + txtAperCheque.Text.PadRight(26);//ds.Tables[0].Rows[0]["SALDO_CAJA_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["SALDO_CAJA_CHEQUE"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["TOTAL_SALDO_CAJA"].ToString().PadRight(13);
								L.Add(s);

								s = " Saldo Tarjetas de Credito         " + ds.Tables[0].Rows[0]["TOTAL_TARJETAS_CRED"].ToString().PadLeft(33);
								L.Add(s);

								s = " Saldo Arqueo Fisico               " + txtArqueoEfectivo.Text.PadRight(13) + txtArqueCheques.Text.PadRight(13) + total.ToString().PadRight(13);//ds.Tables[0].Rows[0]["ARQUEO_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["ARQUEO_CHEQUES"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["TOTAL_ARQUEO"].ToString().PadRight(13);
								L.Add(s);

								s = " Sobrante Faltante                 " + dif.ToString().PadRight(13) + txtDiferenciaCheques.Text.PadRight(13);//ds.Tables[0].Rows[0]["DIFERENCIA_EFECTIVO"].ToString().PadRight(13) + ds.Tables[0].Rows[0]["DIFERENCIA_CHEQUE"].ToString();
								L.Add(s);
								s = "";
								L.Add(s);
								s = "";
								L.Add(s);
							}
							catch { }


							s = "          --------------------       ----------------------";
							L.Add(s);
							s = "              Elaborado                    Revisado";
							L.Add(s);
							//            s = "";
							//            L.Add(s);

							s = " Observaciones: " + txtObserva.Text;
							L.Add(s);
							s = "";
							L.Add(s);



							try
							{
								s = " DESGLOSE EFECTIVO ARQUEO";
								L.Add(s);
								s = " -----------------------------------------";
								L.Add(s);
								s = " BILLETES     Cantidad      Valor";
								L.Add(s);
								s = " -----------------------------------------";
								L.Add(s);
								/*for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
								{
									// s = ds.Tables[3].Rows[i]["DENOMINACION"].ToString() + "                                    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13);
									if (ds.Tables[3].Rows[i]["DENOMINACION"].ToString().Equals("BILLETES"))
									{
										s = "    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(11) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["TOTAL"].ToString().PadRight(13);
										L.Add(s);
									}
								}*/

								for (int i = 0; i < grdBilletes.Rows.Count; i++)
								{
									if (((TextBox)grdBilletes.Rows[i].Cells[3].FindControl("txtCantidad")).Text.Length != 0 && int.Parse(((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text.ToString()) <= 6)//&& 
									{
										//string total = ((TextBox)grdBilletes.Rows[i].FindControl("txtTotal0")).Text;
										s = "    " + ((TextBox)grdBilletes.Rows[i].FindControl("TextBox1")).Text.PadRight(11) +
													 ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text.PadRight(13) +
													 ((TextBox)grdBilletes.Rows[i].FindControl("txtTotal0")).Text.ToString();
										L.Add(s);
									}
								}
								s = " -----------------------------------------";
								L.Add(s);
								s = " MONEDAS    Cantidad         Valor";
								L.Add(s);
								s = " -----------------------------------------";
								L.Add(s);
								for (int i = 0; i < grdBilletes.Rows.Count; i++)//ds.Tables[3].Rows.Count
								{
									/*if (ds.Tables[3].Rows[i]["DENOMINACION"].ToString().Equals("MONEDAS"))
									{
										s = "    " + ds.Tables[3].Rows[i]["CANTIDAD"].ToString().PadRight(11) + ds.Tables[3].Rows[i]["VALOR"].ToString().PadRight(13) + ds.Tables[3].Rows[i]["TOTAL"].ToString().PadRight(13);
										L.Add(s);
									}*/
									if (((TextBox)grdBilletes.Rows[i].Cells[3].FindControl("txtCantidad")).Text.Length != 0 && int.Parse(((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text.ToString()) >= 7)
									{
										s = "    " + ((TextBox)grdBilletes.Rows[i].FindControl("TextBox1")).Text.PadRight(11) +
													 ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text.PadRight(13) +
													 ((TextBox)grdBilletes.Rows[i].FindControl("txtTotal0")).Text.ToString();
										L.Add(s);
									}

								}

								s = " Total Arqueo Efectivo:    " + txtArqueoEfectivo.Text.PadRight(13);//+ ds.Tables[0].Rows[0]["ARQUEO_EFECTIVO"].ToString().PadRight(13);
								L.Add(s);
								s = "";
								L.Add(s);
							}
							catch { }



							int j = 1;
							try
							{
								for (int i = 0; i < grdChequesD.Rows.Count; i++)//ds.Tables[4].Rows.Count
								{
									if (i == 0)
									{
										j = 0;
										s = " DESGLOSE CHEQUES ARQUEO";
										L.Add(s);
										s = " ------------------------------------------------------------------";
										L.Add(s);
										s = " Nombre del Banco                Valor       #Cheque       #Cuenta";
										L.Add(s);
										s = " ------------------------------------------------------------------";
										L.Add(s);

									}

									s = " " + t.igualaDer(grdChequesD.Rows[i].Cells[1].Text, 40) +
										" " + t.igualaDer(grdChequesD.Rows[i].Cells[5].Text, 15) +
										" " + t.igualaDer(grdChequesD.Rows[i].Cells[2].Text, 15)
											 + t.igualaDer(grdChequesD.Rows[i].Cells[3].Text, 15);

									L.Add(s);

								}
								if (j == 0)
								{
									s = " Total Arqueo Cheques: " + txtArqueCheques.Text.PadRight(13);//+ ds.Tables[0].Rows[0]["ARQUEO_CHEQUES"].ToString().PadRight(13);
									L.Add(s);
									s = "";
								}
							}
							catch { }

							L.Add(s);
							s = "";
							L.Add(s);

							s = "             ----------------------        ----------------------";
							L.Add(s);
							s = "                  Elaborado                      Revisado";
							L.Add(s);

							s = chr(27) + chr(64);
							L.Add(s);
							s = chr(27) + chr(33) + chr(0);
							L.Add(s);

							//agregarTexto(L);
							//   agregarTexto1(L, chkImp.Checked);
							agregarTexto1(L, CheckImpDir.Checked);
						}
						catch { }


					}
					catch (Exception ex)
					{
						//OKMessageBox1.ShowMessage("" + ex);
					}

					#endregion
				}
			}
			else
			{
				
				(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : IMPRIMIR CIERRE DE CAJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
				if (sMensajeErrorAUDI.Length == 0)
				{
					OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : IMPRIMIR CIERRE CAJA");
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
			(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CIERRE DE CAJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
			/*if (sMensajeErrorAUDI.Length == 0)
			{
				OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CIERRE CAJA");
				return;
			}
			else
			{
				OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
				return;
			}*/

		}


	}


	protected void lkarqueo2_Click(object sender, EventArgs e)
	{

	}

	r2d2 r = new r2d2();
	protected void btnImpTransacUsr_Click(object sender, EventArgs e)
	{
		try
		{


			clsTexto t = new clsTexto();
			string sIP = Request.UserHostAddress;
			string fic = r.pathTemp + @"temp\TransaccUsr_" + sIP + ".pdf";

			//********INICIO PDF*******
			StringWriter sw = new StringWriter();
			string html = sw.ToString();

			Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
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

			PdfPTable tCabCal = new PdfPTable(8);
			tCabCal.WidthPercentage = 100;
			tCabCal.TotalWidth = page.Width - 90;
			//tCabCal.LockedWidth = true;
			tCabCal.HorizontalAlignment = 0;
			float[] widths = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tCabCal.SetWidths(widths);

			PdfPTable tCabCalNC = new PdfPTable(8);
			tCabCalNC.WidthPercentage = 100;
			tCabCalNC.TotalWidth = page.Width - 90;
			tCabCalNC.HorizontalAlignment = 0;
			float[] widthstCabCalNC = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tCabCalNC.SetWidths(widthstCabCalNC);

			PdfPTable tCabCalEG = new PdfPTable(8);
			tCabCalEG.WidthPercentage = 100;
			tCabCalEG.TotalWidth = page.Width - 90;
			tCabCalEG.HorizontalAlignment = 0;
			float[] widthstCabCalEG = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tCabCalEG.SetWidths(widthstCabCalEG);

			PdfPTable tDetCal = new PdfPTable(8);
			tDetCal.WidthPercentage = 100;
			tDetCal.TotalWidth = page.Width - 90;
			// tDetCal.LockedWidth = true;
			tDetCal.HorizontalAlignment = 0;
			float[] widthstDetCal = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tDetCal.SetWidths(widthstDetCal);
			tDetCal.SpacingBefore = 5f;

			PdfPTable tDetCal1 = new PdfPTable(8);
			tDetCal1.WidthPercentage = 100;
			tDetCal1.TotalWidth = page.Width - 90;
			// tDetCal.LockedWidth = true;
			tDetCal1.HorizontalAlignment = 0;
			float[] widthstDetCal1 = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tDetCal1.SetWidths(widthstDetCal1);
			tDetCal1.SpacingBefore = 5f;

			PdfPTable ttotales = new PdfPTable(11);
			ttotales.WidthPercentage = 100;
			ttotales.TotalWidth = page.Width - 90;
			ttotales.LockedWidth = true;
			ttotales.HorizontalAlignment = 0;
			float[] widthsttotales = new float[] { .1f, .1f, .1f, .09f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
			ttotales.SetWidths(widthsttotales);
			tDetCal.SpacingAfter = 3f;

			PdfPTable tpie = new PdfPTable(3);
			tpie.WidthPercentage = 100;
			tpie.TotalWidth = page.Width - 120;
			tpie.LockedWidth = true;
			tpie.HorizontalAlignment = 0;
			float[] widthstpie = new float[] { .2f, .3f, .1f };
			tpie.SetWidths(widthstpie);
			tpie.SpacingBefore = 10f;
			//tfinf.SpacingAfter = 30f;

			PdfPTable tTitOt = new PdfPTable(3);
			tTitOt.WidthPercentage = 100;
			tTitOt.TotalWidth = page.Width - 120;
			tTitOt.LockedWidth = true;
			tTitOt.HorizontalAlignment = 0;
			float[] widthstTitOt = new float[] { .2f, .3f, .1f };
			tTitOt.SetWidths(widthstTitOt);
			tTitOt.SpacingBefore = 10f;
			//tfinf.SpacingAfter = 30f;

			PdfPTable tCabOT = new PdfPTable(7);
			tCabOT.WidthPercentage = 100;
			tCabOT.TotalWidth = page.Width - 90;
			//tCabCal.LockedWidth = true;
			tCabOT.HorizontalAlignment = 0;
			float[] widthstCabOT = new float[] { .08f, .2f, .1f, .08f, .1f, .1f, .1f };
			tCabOT.SetWidths(widthstCabOT);

			PdfPTable tDetOT = new PdfPTable(7);
			tDetOT.WidthPercentage = 100;
			tDetOT.TotalWidth = page.Width - 90;
			// tDetCal.LockedWidth = true;
			tDetOT.HorizontalAlignment = 0;
			float[] widthstDetOT = new float[] { .08f, .2f, .1f, .08f, .1f, .1f, .1f };
			tDetOT.SetWidths(widthstDetOT);
			tDetOT.SpacingBefore = 5f;

			PdfPTable tDetOT1 = new PdfPTable(7);
			tDetOT1.WidthPercentage = 100;
			tDetOT1.TotalWidth = page.Width - 90;
			// tDetCal.LockedWidth = true;
			tDetOT1.HorizontalAlignment = 0;
			float[] widthstDetOT1 = new float[] { .08f, .2f, .1f, .08f, .1f, .1f, .1f };
			tDetOT1.SetWidths(widthstDetOT1);
			tDetOT1.SpacingBefore = 5f;

			PdfPTable tDetOT2 = new PdfPTable(7);
			tDetOT2.WidthPercentage = 100;
			tDetOT2.TotalWidth = page.Width - 90;
			// tDetCal.LockedWidth = true;
			tDetOT2.HorizontalAlignment = 0;
			float[] widthstDetOT2 = new float[] { .08f, .2f, .1f, .08f, .1f, .1f, .1f };
			tDetOT2.SetWidths(widthstDetOT2);
			tDetOT2.SpacingBefore = 5f;

			PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
			celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd.HorizontalAlignment = Element.ALIGN_CENTER;
			celd.Colspan = 3;
			tcab.AddCell(celd);

			PdfPCell celd1 = new PdfPCell(new Phrase("TRANSACCIONES NORMALES DEL DÍA\n", letravalorPat));
			celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd1.HorizontalAlignment = Element.ALIGN_CENTER;
			celd1.Colspan = 3;
			tcab.AddCell(celd1);

			PdfPCell celd2 = new PdfPCell(new Phrase("Usuario :    " + ((objUsario)Session["usuarios"]).SNomApe, letravalor));
			celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd2.HorizontalAlignment = Element.ALIGN_LEFT;
			celd2.Colspan = 3;
			tcab.AddCell(celd2);

			PdfPCell celd3 = new PdfPCell(new Phrase("Fecha   :    " + Convert.ToDateTime(txtFechaFix.Text).ToLongDateString(), letravalor)); // DateTime.Now.ToString("dd/MM/yyyy")
			celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd3.HorizontalAlignment = Element.ALIGN_LEFT;
			celd3.Colspan = 3;
			tcab.AddCell(celd3);

			PdfPCell celd4 = new PdfPCell(new Phrase("Sucursal  :    " + ((objUsario)Session["usuarios"]).SNomSuc, letravalor)); // DateTime.Now.ToString("dd/MM/yyyy")
			celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd4.HorizontalAlignment = Element.ALIGN_LEFT;
			celd4.Colspan = 3;
			tcab.AddCell(celd4);

			Doc.Add(tcab);

			//********************INICIO DETALLE*****************************
			PdfPCell celdtit = new PdfPCell(new Phrase("\nTRANSACCIONES : DEPOSITOS\n\n", letravalor));
			celdtit.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdtit.HorizontalAlignment = Element.ALIGN_LEFT;
			celdtit.Colspan = 8;
			tCabCal.AddCell(celdtit);


			//********************INICIO DETALLE*****************************
			objUsario objUse = (objUsario)Session["usuarios"];
			objGeneral objGen = (objGeneral)Session["servidor"];
			DataSet dt, dOt;

			if (Convert.ToDecimal(txtNumCierre.Text) == 0 && Convert.ToDateTime(txtFechaFix.Text).ToString("dd/MM/yyyy") == System.DateTime.Now.ToString())
			{
				dt = (new clsReportes(objGen)).p_reporte_transacciones("1", "99999999999999", "1", "2",
				 objUse.SCodigoUser, objUse.SCodigoUser, //  "787", "787",
				"1", "1", objUse.SCodSuc, objUse.SCodSuc, //  "8", "8", 
				"1", "1", "1", "1", "1", "28", "1", "40", "1", "200"
				, DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy"), DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy"), out sError);
				//, "23/10/2018", "23/10/2018", out sError);


				dOt = (new clsReportes(objGen)).p_reporte_ot_transacciones(objUse.SCodigoUser, objUse.SCodigoUser, "1", "1", objUse.SCodSuc, objUse.SCodSuc,//"787", "787",  
				"1", "1", "1", "4", //"549", "549", 
				"1", "1"
				, DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy"), DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy"), out sError);
				//, "02/10/2019", "02/10/2019", out sError);
			}
			else
			{
				dt = (new clsReportes(objGen)).p_reporte_transacciones("1", "99999999999999", "1", "2",
				objUse.SCodigoUser, objUse.SCodigoUser,//"787", "787",
				"1", "1", objUse.SCodSuc, objUse.SCodSuc,//               
				"1", "1", "1", "1", "1", "28", "1", "40", "1", "200"
				, Convert.ToDateTime(txtFechaFix.Text).ToString("dd/MM/yyyy"), Convert.ToDateTime(txtFechaFix.Text).ToString("dd/MM/yyyy"), out sError);
				//, "23/10/2018", "23/10/2018", out sError);


				dOt = (new clsReportes(objGen)).p_reporte_ot_transacciones(objUse.SCodigoUser, objUse.SCodigoUser, "1", "1", objUse.SCodSuc, objUse.SCodSuc, // "787", "787",
				"1", "1", "1", "4", //"549", "549", 
				"1", "1"
				, Convert.ToDateTime(txtFechaFix.Text).ToString("dd/MM/yyyy"), Convert.ToDateTime(txtFechaFix.Text).ToString("dd/MM/yyyy"), out sError);
				//, "02/10/2019", "02/10/2019", out sError);

			}

			decimal v1 = 0, v2 = 0, v3 = 0, contCaho = 0, CabAHO = 0;


			//PdfPCell celdTit = new PdfPCell(new Phrase("Ingresos: ", letravalor));
			//celdTit.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//celdTit.HorizontalAlignment = Element.ALIGN_LEFT;
			//celdTit.Colspan = 8;
			//tDetCal.AddCell(celdTit);

			///AHORROS
			for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
			{
				if (dt.Tables[0].Rows[i]["DEB_CRE"].ToString().Trim().Equals("C") && dt.Tables[0].Rows[i]["TRANSACCION"].ToString().Trim().Equals("DEPOSITOS") && dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString().Trim().Equals("1") || dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString().Trim().Equals("10"))
				{
					contCaho = contCaho + 1;

					if (CabAHO == 0)
					{
						PdfPCell celdtitAH = new PdfPCell(new Phrase("AHORROS VISTA\n", letravalor));
						celdtitAH.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdtitAH.HorizontalAlignment = Element.ALIGN_LEFT;
						celdtitAH.Colspan = 8;
						tCabCal.AddCell(celdtitAH);

						PdfPCell celdOrden = new PdfPCell(new Phrase("Orden", letravalor));
						celdOrden.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celdOrden.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCal.AddCell(celdOrden);

						PdfPCell celd6 = new PdfPCell(new Phrase("Cod.Socio", letravalor));
						celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd6.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCal.AddCell(celd6);
						PdfPCell celd7 = new PdfPCell(new Phrase("Nombre", letravalor));
						celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd7.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCal.AddCell(celd7);
						PdfPCell celd8 = new PdfPCell(new Phrase("# Comprob", letravalor));
						celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd8.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCal.AddCell(celd8);
						//PdfPCell celd8a = new PdfPCell(new Phrase("Cod.Movi", letravalor));
						//celd8a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd8a.HorizontalAlignment = Element.ALIGN_CENTER;
						//tCabCal.AddCell(celd8a);
						//PdfPCell celd9 = new PdfPCell(new Phrase("Transacción", letravalor));
						//celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd9.HorizontalAlignment = Element.ALIGN_CENTER;
						// tCabCal.AddCell(celd9);
						PdfPCell celd10 = new PdfPCell(new Phrase("Hora", letravalor));
						celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd10.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCal.AddCell(celd10);
						PdfPCell celd11 = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
						celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd11.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCal.AddCell(celd11);
						PdfPCell celd12 = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
						celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd12.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCal.AddCell(celd12);
						PdfPCell celd13 = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
						celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd13.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCal.AddCell(celd13);

						Doc.Add(tCabCal);
						CabAHO = 1;

					}

					PdfPCell celdOrdC = new PdfPCell(new Phrase("" + contCaho, letravalor));
					celdOrdC.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOrdC.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCal.AddCell(celdOrdC);

					PdfPCell celd16 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_socio"].ToString().Trim(), letravalor));
					celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd16.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCal.AddCell(celd16);

					PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["socio"].ToString().Trim(), letravalor));
					celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd17.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCal.AddCell(celd17);

					PdfPCell celd18 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd18.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCal.AddCell(celd18);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal.AddCell(celd18a);

					PdfPCell celd19 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["transaccion"].ToString().Trim(), letravalor));
					celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd19.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal.AddCell(celd19);
					PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
					celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd20.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCal.AddCell(celd20);
					PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCal.AddCell(celd21);
					PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCal.AddCell(celd22);
					PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCal.AddCell(celd23);

					try
					{
						v1 = v1 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						v2 = v2 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						v3 = v3 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion


					}
					catch { }

				}

			}


			PdfPCell celd24 = new PdfPCell(new Phrase("TOTAL INGRESOS AHORROS VISTA : ", letravalorTot));
			celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd24.HorizontalAlignment = Element.ALIGN_RIGHT;
			celd24.Colspan = 5;
			tDetCal.AddCell(celd24);

			PdfPCell celd25 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00"), letravalorTot));
			celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd25.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCal.AddCell(celd25);

			PdfPCell celd26 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
			celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd26.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCal.AddCell(celd26);

			PdfPCell celd27 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00") + "\n\n", letravalorTot));
			celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCal.AddCell(celd27);

			CabAHO = 0;
			Doc.Add(tDetCal);


			///CERTIFICADO DE APORTACION
			///
			PdfPTable tCabCalApo = new PdfPTable(8);
			tCabCalApo.WidthPercentage = 100;
			tCabCalApo.TotalWidth = page.Width - 90;
			//tCabCal.LockedWidth = true;
			tCabCalApo.HorizontalAlignment = 0;
			float[] widthstCabCalApo = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tCabCalApo.SetWidths(widthstCabCalApo);

			PdfPTable tDetCalApo = new PdfPTable(8);
			tDetCalApo.WidthPercentage = 100;
			tDetCalApo.TotalWidth = page.Width - 90;
			// tDetCal.LockedWidth = true;
			tDetCalApo.HorizontalAlignment = 0;
			float[] widthstDetCalApo = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tDetCalApo.SetWidths(widthstDetCalApo);
			tDetCalApo.SpacingBefore = 5f;


			decimal contApo = 0, CabAPO = 0, vApo1 = 0, vApo2 = 0, vApo3 = 0;
			for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
			{

				if (dt.Tables[0].Rows[i]["DEB_CRE"].ToString().Trim().Equals("C") && dt.Tables[0].Rows[i]["TRANSACCION"].ToString().Trim().Equals("DEPOSITOS") && dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString().Trim().Equals("2"))
				{
					contApo = contApo + 1;

					if (CabAPO == 0)
					{
						PdfPCell celdtitAPO = new PdfPCell(new Phrase("\nCERTIFICADOS DE APORTACIóN\n", letravalor));
						celdtitAPO.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdtitAPO.HorizontalAlignment = Element.ALIGN_LEFT;
						celdtitAPO.Colspan = 8;
						tCabCalApo.AddCell(celdtitAPO);

						PdfPCell celdOrden = new PdfPCell(new Phrase("Orden", letravalor));
						celdOrden.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celdOrden.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalApo.AddCell(celdOrden);

						PdfPCell celd6 = new PdfPCell(new Phrase("Cod.Socio", letravalor));
						celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd6.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalApo.AddCell(celd6);
						PdfPCell celd7 = new PdfPCell(new Phrase("Nombre", letravalor));
						celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd7.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalApo.AddCell(celd7);
						PdfPCell celd8 = new PdfPCell(new Phrase("# Comprob", letravalor));
						celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd8.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalApo.AddCell(celd8);
						//PdfPCell celd8a = new PdfPCell(new Phrase("Cod.Movi", letravalor));
						//celd8a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd8a.HorizontalAlignment = Element.ALIGN_CENTER;
						//tCabCal.AddCell(celd8a);
						//PdfPCell celd9 = new PdfPCell(new Phrase("Transacción", letravalor));
						//celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd9.HorizontalAlignment = Element.ALIGN_CENTER;
						// tCabCal.AddCell(celd9);
						PdfPCell celd10 = new PdfPCell(new Phrase("Hora", letravalor));
						celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd10.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalApo.AddCell(celd10);
						PdfPCell celd11 = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
						celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd11.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalApo.AddCell(celd11);
						PdfPCell celd12 = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
						celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd12.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalApo.AddCell(celd12);
						PdfPCell celd13 = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
						celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd13.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalApo.AddCell(celd13);

						Doc.Add(tCabCalApo);
						CabAPO = 1;

					}

					PdfPCell celdOrdC = new PdfPCell(new Phrase("" + contApo, letravalor));
					celdOrdC.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOrdC.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCalApo.AddCell(celdOrdC);

					PdfPCell celd16 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_socio"].ToString().Trim(), letravalor));
					celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd16.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalApo.AddCell(celd16);

					PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["socio"].ToString().Trim(), letravalor));
					celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd17.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalApo.AddCell(celd17);
					PdfPCell celd18 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd18.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalApo.AddCell(celd18);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal.AddCell(celd18a);

					PdfPCell celd19 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["transaccion"].ToString().Trim(), letravalor));
					celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd19.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal.AddCell(celd19);
					PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
					celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd20.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCalApo.AddCell(celd20);
					PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalApo.AddCell(celd21);
					PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalApo.AddCell(celd22);
					PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalApo.AddCell(celd23);

					try
					{
						vApo1 = vApo1 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						vApo2 = vApo2 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						vApo3 = vApo3 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion


					}
					catch { }

				}

			}

			PdfPCell celd24a = new PdfPCell(new Phrase("TOTAL INGRESOS  CERTIFICADOS:   ", letravalorTot));
			celd24a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd24a.HorizontalAlignment = Element.ALIGN_RIGHT;
			celd24a.Colspan = 5;
			tDetCalApo.AddCell(celd24a);

			PdfPCell celd25a = new PdfPCell(new Phrase(Convert.ToDecimal(vApo1).ToString("###,##0.00"), letravalorTot));
			celd25a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd25a.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalApo.AddCell(celd25a);

			PdfPCell celd26a = new PdfPCell(new Phrase(Convert.ToDecimal(vApo2).ToString("###,##0.00"), letravalorTot));
			celd26a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd26a.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalApo.AddCell(celd26a);

			PdfPCell celd27a = new PdfPCell(new Phrase(Convert.ToDecimal(vApo3).ToString("###,##0.00") + "\n\n", letravalorTot));
			celd27a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd27a.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalApo.AddCell(celd27a);

			CabAPO = 0;
			Doc.Add(tDetCalApo);


			///AHORROS ENCAJE
			///
			PdfPTable tCabCalEnc = new PdfPTable(8);
			tCabCalEnc.WidthPercentage = 100;
			tCabCalEnc.TotalWidth = page.Width - 90;
			//tCabCal.LockedWidth = true;
			tCabCalEnc.HorizontalAlignment = 0;
			float[] widthstCabCalEnc = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tCabCalEnc.SetWidths(widthstCabCalEnc);

			PdfPTable tDetCalEnc = new PdfPTable(8);
			tDetCalEnc.WidthPercentage = 100;
			tDetCalEnc.TotalWidth = page.Width - 90;
			// tDetCal.LockedWidth = true;
			tDetCalEnc.HorizontalAlignment = 0;
			float[] widthstDetCalEnc = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tDetCalEnc.SetWidths(widthstDetCalEnc);
			tDetCalEnc.SpacingBefore = 5f;

			decimal contEnc = 0, CabAHENCJ = 0, vEnc1 = 0, vEnc2 = 0, vEnc3 = 0;

			for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
			{
				if (dt.Tables[0].Rows[i]["DEB_CRE"].ToString().Trim().Equals("C") && dt.Tables[0].Rows[i]["TRANSACCION"].ToString().Trim().Equals("DEPOSITOS") && dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString().Trim().Equals("4"))
				{
					contEnc = contEnc + 1;

					if (CabAHENCJ == 0)
					{
						PdfPCell celdtitAPO = new PdfPCell(new Phrase("\nAHORROS ENCAJE\n", letravalor));
						celdtitAPO.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdtitAPO.HorizontalAlignment = Element.ALIGN_LEFT;
						celdtitAPO.Colspan = 8;
						tCabCalEnc.AddCell(celdtitAPO);

						PdfPCell celdOrden = new PdfPCell(new Phrase("Orden", letravalor));
						celdOrden.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celdOrden.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEnc.AddCell(celdOrden);

						PdfPCell celd6 = new PdfPCell(new Phrase("Cod.Socio", letravalor));
						celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd6.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEnc.AddCell(celd6);

						PdfPCell celd7 = new PdfPCell(new Phrase("Nombre", letravalor));
						celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd7.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEnc.AddCell(celd7);

						PdfPCell celd8 = new PdfPCell(new Phrase("# Comprob", letravalor));
						celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd8.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEnc.AddCell(celd8);
						//PdfPCell celd8a = new PdfPCell(new Phrase("Cod.Movi", letravalor));
						//celd8a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd8a.HorizontalAlignment = Element.ALIGN_CENTER;
						//tCabCal.AddCell(celd8a);
						//PdfPCell celd9 = new PdfPCell(new Phrase("Transacción", letravalor));
						//celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd9.HorizontalAlignment = Element.ALIGN_CENTER;
						// tCabCal.AddCell(celd9);
						PdfPCell celd10 = new PdfPCell(new Phrase("Hora", letravalor));
						celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd10.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEnc.AddCell(celd10);

						PdfPCell celd11 = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
						celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd11.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEnc.AddCell(celd11);

						PdfPCell celd12 = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
						celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd12.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEnc.AddCell(celd12);

						PdfPCell celd13 = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
						celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd13.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEnc.AddCell(celd13);

						Doc.Add(tCabCalEnc);
						CabAHENCJ = 1;

					}

					PdfPCell celdOrdC = new PdfPCell(new Phrase("" + contEnc, letravalor));
					celdOrdC.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOrdC.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCalEnc.AddCell(celdOrdC);

					PdfPCell celd16 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_socio"].ToString().Trim(), letravalor));
					celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd16.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalEnc.AddCell(celd16);

					PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["socio"].ToString().Trim(), letravalor));
					celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd17.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalEnc.AddCell(celd17);
					PdfPCell celd18 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd18.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalEnc.AddCell(celd18);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal.AddCell(celd18a);

					PdfPCell celd19 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["transaccion"].ToString().Trim(), letravalor));
					celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd19.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal.AddCell(celd19);
					PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
					celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd20.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCalEnc.AddCell(celd20);
					PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalEnc.AddCell(celd21);
					PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalEnc.AddCell(celd22);
					PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalEnc.AddCell(celd23);

					try
					{
						vEnc1 = vEnc1 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						vEnc2 = vEnc2 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						vEnc3 = vEnc3 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion


					}
					catch { }

				}
			}

			PdfPCell celd24b = new PdfPCell(new Phrase("TOTAL INGRESOS ENCAJE:   ", letravalorTot));
			celd24b.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd24b.HorizontalAlignment = Element.ALIGN_RIGHT;
			celd24b.Colspan = 5;
			tDetCalEnc.AddCell(celd24b);

			PdfPCell celd25b = new PdfPCell(new Phrase(Convert.ToDecimal(vEnc1).ToString("###,##0.00"), letravalorTot));
			celd25b.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd25b.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalEnc.AddCell(celd25b);

			PdfPCell celd26b = new PdfPCell(new Phrase(Convert.ToDecimal(vEnc2).ToString("###,##0.00"), letravalorTot));
			celd26b.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd26b.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalEnc.AddCell(celd26b);

			PdfPCell celd27b = new PdfPCell(new Phrase(Convert.ToDecimal(vEnc3).ToString("###,##0.00") + "\n\n", letravalorTot));
			celd27b.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd27b.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalEnc.AddCell(celd27b);

			CabAHENCJ = 0;
			Doc.Add(tDetCalEnc);

			///NOTA DE CREDITO
			///
			//PdfPTable tCabCalNDC = new PdfPTable(8);
			//tCabCalNDC.WidthPercentage = 100;
			//tCabCalNDC.TotalWidth = page.Width - 90;
			////tCabCal.LockedWidth = true;
			//tCabCalNDC.HorizontalAlignment = 0;
			//float[] widthstCabCalNDC = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			//tCabCalNDC.SetWidths(widthstCabCalNDC);

			//PdfPTable tDetCalNDC = new PdfPTable(8);
			//tDetCalNDC.WidthPercentage = 100;
			//tDetCalNDC.TotalWidth = page.Width - 90;
			//// tDetCal.LockedWidth = true;
			//tDetCalNDC.HorizontalAlignment = 0;
			//float[] widthstDetCalNDC = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			//tDetCalNDC.SetWidths(widthstDetCalNDC);
			//tDetCalNDC.SpacingBefore = 5f;

			//decimal contNdc = 0, CabNdc = 0, vNdc1 = 0, vNdc2 = 0, vNdc3 = 0;

			//for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
			//{
			//	if (dt.Tables[0].Rows[i]["DEB_CRE"].ToString().Trim().Equals("C") && dt.Tables[0].Rows[i]["TRANSACCION"].ToString().Trim().Equals("NOTAS DE CREDITO"))
			//	{
			//		if (CabNdc == 0)
			//		{
			//			PdfPCell celdtitNC = new PdfPCell(new Phrase("\nTRANSACCIONES : NOTAS DE CRÉDITO\n\n", letravalor));
			//			celdtitNC.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//			celdtitNC.HorizontalAlignment = Element.ALIGN_LEFT;
			//			celdtitNC.Colspan = 8;
			//			tDetCalNDC.AddCell(celdtitNC);

			//			PdfPCell celdOrdenNC = new PdfPCell(new Phrase("Orden", letravalor));
			//			celdOrdenNC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//			celdOrdenNC.HorizontalAlignment = Element.ALIGN_CENTER;
			//			tDetCalNDC.AddCell(celdOrdenNC);

			//			PdfPCell celd6NC = new PdfPCell(new Phrase("Cod.Socio", letravalor));
			//			celd6NC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//			celd6NC.HorizontalAlignment = Element.ALIGN_CENTER;
			//			tDetCalNDC.AddCell(celd6NC);
			//			PdfPCell celd7NC = new PdfPCell(new Phrase("Nombre", letravalor));
			//			celd7NC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//			celd7NC.HorizontalAlignment = Element.ALIGN_CENTER;
			//			tDetCalNDC.AddCell(celd7NC);

			//			PdfPCell celd8NC = new PdfPCell(new Phrase("# Comprob", letravalor));
			//			celd8NC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//			celd8NC.HorizontalAlignment = Element.ALIGN_CENTER;
			//			tDetCalNDC.AddCell(celd8NC);

			//			PdfPCell celd10NC = new PdfPCell(new Phrase("Hora", letravalor));
			//			celd10NC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//			celd10NC.HorizontalAlignment = Element.ALIGN_CENTER;
			//			tDetCalNDC.AddCell(celd10NC);

			//			PdfPCell celd11NC = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
			//			celd11NC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//			celd11NC.HorizontalAlignment = Element.ALIGN_CENTER;
			//			tDetCalNDC.AddCell(celd11NC);
			//			PdfPCell celd12NC = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
			//			celd12NC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//			celd12NC.HorizontalAlignment = Element.ALIGN_CENTER;
			//			tDetCalNDC.AddCell(celd12NC);
			//			PdfPCell celd13NC = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
			//			celd13NC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//			celd13NC.HorizontalAlignment = Element.ALIGN_CENTER;
			//			tDetCalNDC.AddCell(celd13NC);

			//			Doc.Add(tDetCalNDC);
			//			CabNdc = 1;

			//		}
			//		//contCNd = contCNd + 1;

			//		PdfPCell celdOrdCNd = new PdfPCell(new Phrase("" + contNdc, letravalor));
			//		celdOrdCNd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celdOrdCNd.HorizontalAlignment = Element.ALIGN_CENTER;
			//		tDetCalNDC.AddCell(celdOrdCNd);

			//		PdfPCell celd16Nd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_socio"].ToString().Trim(), letravalor));
			//		celd16Nd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celd16Nd.HorizontalAlignment = Element.ALIGN_LEFT;
			//		tDetCalNDC.AddCell(celd16Nd);

			//		PdfPCell celd17Nd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["socio"].ToString().Trim(), letravalor));
			//		celd17Nd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celd17Nd.HorizontalAlignment = Element.ALIGN_LEFT;
			//		tDetCalNDC.AddCell(celd17Nd);

			//		PdfPCell celd18Nd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
			//		celd18Nd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celd18Nd.HorizontalAlignment = Element.ALIGN_LEFT;
			//		tDetCalNDC.AddCell(celd18Nd);
			//		//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
			//		//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
			//		//tDetCal.AddCell(celd18a);

			//		PdfPCell celd19Nd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["transaccion"].ToString().Trim(), letravalor));
			//		celd19Nd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celd19Nd.HorizontalAlignment = Element.ALIGN_LEFT;
			//		//tDetCal.AddCell(celd19);
			//		PdfPCell celd20Nd = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
			//		celd20Nd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celd20Nd.HorizontalAlignment = Element.ALIGN_CENTER;
			//		tDetCalNDC.AddCell(celd20Nd);
			//		PdfPCell celd21Nd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
			//		celd21Nd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celd21Nd.HorizontalAlignment = Element.ALIGN_RIGHT;
			//		tDetCalNDC.AddCell(celd21Nd);
			//		PdfPCell celd22Nd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
			//		celd22Nd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celd22Nd.HorizontalAlignment = Element.ALIGN_RIGHT;
			//		tDetCalNDC.AddCell(celd22Nd);
			//		PdfPCell celd23Nd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
			//		celd23Nd.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//		celd23Nd.HorizontalAlignment = Element.ALIGN_RIGHT;
			//		tDetCalNDC.AddCell(celd23Nd);

			//		try
			//		{
			//			vNdc1 = vNdc1 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
			//			vNdc2 = vNdc2 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
			//			vNdc3 = vNdc3 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion


			//		}
			//		catch { }
			//	}
			//}

			//PdfPCell celd24bNDC = new PdfPCell(new Phrase("TOTAL INGRESOS ENCAJE:   ", letravalorTot));
			//celd24bNDC.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//celd24bNDC.HorizontalAlignment = Element.ALIGN_RIGHT;
			//celd24bNDC.Colspan = 5;
			//tDetCalNDC.AddCell(celd24bNDC);

			//PdfPCell celd25bNDC = new PdfPCell(new Phrase(Convert.ToDecimal(vEnc1).ToString("###,##0.00"), letravalorTot));
			//celd25bNDC.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//celd25bNDC.HorizontalAlignment = Element.ALIGN_RIGHT;
			//tDetCalNDC.AddCell(celd25bNDC);

			//PdfPCell celd26bNDC = new PdfPCell(new Phrase(Convert.ToDecimal(vEnc2).ToString("###,##0.00"), letravalorTot));
			//celd26bNDC.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//celd26bNDC.HorizontalAlignment = Element.ALIGN_RIGHT;
			//tDetCalNDC.AddCell(celd26bNDC);

			//PdfPCell celd27bNDC = new PdfPCell(new Phrase(Convert.ToDecimal(vEnc3).ToString("###,##0.00") + "\n\n", letravalorTot));
			//celd27bNDC.BorderColor = iTextSharp.text.BaseColor.WHITE;
			//celd27bNDC.HorizontalAlignment = Element.ALIGN_RIGHT;
			//tDetCalNDC.AddCell(celd27bNDC);
			//CabNdc = 0;
			////Doc.Add(tDetCalNDC);

			//////////////////
			///
			decimal v4 = 0, v5 = 0, v6 = 0, cont = 0, CabEG = 0;

			for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
			{
				if (dt.Tables[0].Rows[i]["DEB_CRE"].ToString().Trim().Equals("D") && dt.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString().Trim().Equals("2"))
				{
					if (CabEG == 0)
					{
						PdfPCell celdtitEG = new PdfPCell(new Phrase("\nTRANSACCIONES : RETIROS\n\n", letravalor));
						celdtitEG.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdtitEG.HorizontalAlignment = Element.ALIGN_LEFT;
						celdtitEG.Colspan = 8;
						tCabCalEG.AddCell(celdtitEG);

						PdfPCell celdOrdenEG = new PdfPCell(new Phrase("Orden", letravalor));
						celdOrdenEG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celdOrdenEG.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEG.AddCell(celdOrdenEG);

						PdfPCell celd6EG = new PdfPCell(new Phrase("Cod.Socio", letravalor));
						celd6EG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd6EG.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEG.AddCell(celd6EG);
						PdfPCell celd7EG = new PdfPCell(new Phrase("Nombre", letravalor));
						celd7EG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd7EG.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEG.AddCell(celd7EG);
						PdfPCell celd8EG = new PdfPCell(new Phrase("# Comprob", letravalor));
						celd8EG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd8EG.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEG.AddCell(celd8EG);
						//PdfPCell celd8a = new PdfPCell(new Phrase("Cod.Movi", letravalor));
						//celd8a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd8a.HorizontalAlignment = Element.ALIGN_CENTER;
						//tCabCal.AddCell(celd8a);
						//PdfPCell celd9 = new PdfPCell(new Phrase("Transacción", letravalor));
						//celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd9.HorizontalAlignment = Element.ALIGN_CENTER;
						// tCabCal.AddCell(celd9);
						PdfPCell celd10EG = new PdfPCell(new Phrase("Hora", letravalor));
						celd10EG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd10EG.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEG.AddCell(celd10EG);
						PdfPCell celd11EG = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
						celd11EG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd11EG.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEG.AddCell(celd11EG);
						PdfPCell celd12EG = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
						celd12EG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd12EG.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEG.AddCell(celd12EG);
						PdfPCell celd13EG = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
						celd13EG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd13EG.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCalEG.AddCell(celd13EG);

						Doc.Add(tCabCalEG);
						CabEG = 1;
					}
					cont = cont + 1;

					PdfPCell celOrdDeb = new PdfPCell(new Phrase("" + cont, letravalor));
					celOrdDeb.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celOrdDeb.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCal1.AddCell(celOrdDeb);

					PdfPCell celd16 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_socio"].ToString().Trim(), letravalor));
					celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd16.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCal1.AddCell(celd16);

					PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["socio"].ToString().Trim(), letravalor));
					celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd17.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCal1.AddCell(celd17);
					PdfPCell celd18 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd18.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCal1.AddCell(celd18);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal1.AddCell(celd18a);
					PdfPCell celd19 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["transaccion"].ToString().Trim(), letravalor));
					celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd19.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal1.AddCell(celd19);
					PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor)); //DateTime.Now.ToString("hh:mm:ss")
					celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd20.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCal1.AddCell(celd20);
					PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCal1.AddCell(celd21);
					PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCal1.AddCell(celd22);
					PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCal1.AddCell(celd23);

					try
					{
						v4 = v4 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						v5 = v5 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						v6 = v6 + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion
					}
					catch { }

				}


			}

			PdfPCell celd24c = new PdfPCell(new Phrase("TOTAL EGRESOS :     ", letravalorTot));
			celd24c.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd24c.HorizontalAlignment = Element.ALIGN_RIGHT;
			celd24c.Colspan = 5;
			tDetCal1.AddCell(celd24c);

			PdfPCell celd25c = new PdfPCell(new Phrase(Convert.ToDecimal(v4).ToString("###,##0.00"), letravalorTot));
			celd25c.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd25c.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCal1.AddCell(celd25c);

			PdfPCell celd26c = new PdfPCell(new Phrase(Convert.ToDecimal(v5).ToString("###,##0.00"), letravalorTot));
			celd26c.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd26c.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCal1.AddCell(celd26c);

			PdfPCell celd27c = new PdfPCell(new Phrase(Convert.ToDecimal(v6).ToString("###,##0.00"), letravalorTot));
			celd27c.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd27c.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCal1.AddCell(celd27c);
			CabEG = 0;
			Doc.Add(tDetCal1);

			///////////////////////////////   Otras Transaciones   ///////////////////////////////////////

			PdfPCell celdOT1 = new PdfPCell(new Phrase("OTRAS TRANSACCIONES DEL DÍA\n\n", letravalorPat));
			celdOT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdOT1.HorizontalAlignment = Element.ALIGN_CENTER;
			celdOT1.Colspan = 3;
			tTitOt.AddCell(celdOT1);

			Doc.Add(tTitOt);

			//********************INICIO DETALLE*****************************
			PdfPCell celdOtOrden = new PdfPCell(new Phrase("Orden", letravalor));
			celdOtOrden.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			celdOtOrden.HorizontalAlignment = Element.ALIGN_CENTER;
			tCabOT.AddCell(celdOtOrden);

			PdfPCell celdOt = new PdfPCell(new Phrase("Transacción", letravalor));
			celdOt.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			celdOt.HorizontalAlignment = Element.ALIGN_CENTER;
			tCabOT.AddCell(celdOt);

			PdfPCell celdOt1 = new PdfPCell(new Phrase("# Comprob", letravalor));
			celdOt1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			celdOt1.HorizontalAlignment = Element.ALIGN_CENTER;
			tCabOT.AddCell(celdOt1);

			PdfPCell celdOt2 = new PdfPCell(new Phrase("Hora", letravalor));
			celdOt2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			celdOt2.HorizontalAlignment = Element.ALIGN_CENTER;
			tCabOT.AddCell(celdOt2);
			//PdfPCell celd8a = new PdfPCell(new Phrase("Cod.Movi", letravalor));
			//celd8a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			//celd8a.HorizontalAlignment = Element.ALIGN_CENTER;
			//tCabCal.AddCell(celd8a);
			PdfPCell celdOt3 = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
			celdOt3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			celdOt3.HorizontalAlignment = Element.ALIGN_CENTER;
			tCabOT.AddCell(celdOt3);

			PdfPCell celdOt4 = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
			celdOt4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			celdOt4.HorizontalAlignment = Element.ALIGN_CENTER;
			tCabOT.AddCell(celdOt4);

			PdfPCell celdOt5 = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
			celdOt5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			celdOt5.HorizontalAlignment = Element.ALIGN_CENTER;
			tCabOT.AddCell(celdOt5);

			PdfPCell celdOt6 = new PdfPCell(new Phrase("Observación", letravalor));
			celdOt6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
			celdOt6.HorizontalAlignment = Element.ALIGN_CENTER;
			// tCabOT.AddCell(celdOt6);

			Doc.Add(tCabOT);

			decimal vOt1 = 0, vOt2 = 0, vOt3 = 0, contOtC = 0, stotalConcepto = 0, bandera = 0;
			string codConcepOT = "";
			// decimal vOt1 = 0, vOt2 = 0, vOt3 = 0, contOtC = 0;

			for (int i = 0; i < dOt.Tables[0].Rows.Count; i++)
			{
				if (codConcepOT.ToString() != dOt.Tables[0].Rows[i]["codigo_concepto_ot"].ToString().Trim())
				{
					if (codConcepOT.Length == 0)
					{
						codConcepOT = "";
						stotalConcepto = 0;
						bandera = 1;
					}

					if (bandera == 0)
					{

						PdfPCell celdTotOta = new PdfPCell(new Phrase("TOTAL :   ", letravalorTot));
						celdTotOta.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdTotOta.HorizontalAlignment = Element.ALIGN_RIGHT;
						celdTotOta.Colspan = 4;
						tDetOT.AddCell(celdTotOta);

						PdfPCell celdTotOt1a = new PdfPCell(new Phrase(Convert.ToDecimal(vOt1).ToString("####,##0.00"), letravalorTot));
						celdTotOt1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdTotOt1a.HorizontalAlignment = Element.ALIGN_RIGHT;
						tDetOT.AddCell(celdTotOt1a);

						PdfPCell celdTotOt2a = new PdfPCell(new Phrase(Convert.ToDecimal(vOt2).ToString("####,##0.00"), letravalorTot));
						celdTotOt2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdTotOt2a.HorizontalAlignment = Element.ALIGN_RIGHT;
						tDetOT.AddCell(celdTotOt2a);

						PdfPCell celdTotOt3a = new PdfPCell(new Phrase(Convert.ToDecimal(vOt3).ToString("####,##0.00") + "\n\n", letravalorTot));
						celdTotOt3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdTotOt3a.HorizontalAlignment = Element.ALIGN_RIGHT;
						tDetOT.AddCell(celdTotOt3a);

						bandera = 1;
						contOtC = 0;
						codConcepOT = "";
						vOt1 = 0;
						vOt2 = 0;
						vOt3 = 0;
					}
				}

				if (dOt.Tables[0].Rows[i]["DEB_CRE"].ToString().Trim().Equals("C"))
				{
					if (codConcepOT.Length == 0)
					{
						codConcepOT = dOt.Tables[0].Rows[i]["codigo_concepto_ot"].ToString().Trim();
						bandera = 0;
					}

					contOtC = contOtC + 1;

					PdfPCell celdOt8 = new PdfPCell(new Phrase("" + contOtC, letravalor));
					celdOt8.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt8.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetOT.AddCell(celdOt8);

					PdfPCell celdOt9 = new PdfPCell(new Phrase(dOt.Tables[0].Rows[i]["Transaccion"].ToString().Trim(), letravalor));
					celdOt9.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt9.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetOT.AddCell(celdOt9);

					PdfPCell celdOt10 = new PdfPCell(new Phrase(dOt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celdOt10.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt10.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetOT.AddCell(celdOt10);

					PdfPCell celdOt11 = new PdfPCell(new Phrase(Convert.ToDateTime(dOt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
					celdOt11.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt11.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetOT.AddCell(celdOt11);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal.AddCell(celd18a);

					PdfPCell celdOt12 = new PdfPCell(new Phrase(Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celdOt12.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt12.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetOT.AddCell(celdOt12);

					PdfPCell celdOt13 = new PdfPCell(new Phrase(Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celdOt13.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt13.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetOT.AddCell(celdOt13);

					PdfPCell celdOt14 = new PdfPCell(new Phrase(Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celdOt14.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt14.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetOT.AddCell(celdOt14);

					PdfPCell celdOt15 = new PdfPCell(new Phrase(dOt.Tables[0].Rows[i]["movi_observac"].ToString().Trim(), letravalor));
					celdOt15.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt15.HorizontalAlignment = Element.ALIGN_RIGHT;
					//tDetOT.AddCell(celdOt15);

					try
					{
						vOt1 = vOt1 + Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						vOt2 = vOt2 + Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						vOt3 = vOt3 + Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion
					}
					catch { }

					//if (dOt.Tables[0].Rows[i]["codigo_concepto_ot"].ToString().Trim() != codConcepOT)
					//{
					//    codConcepOT = "";
					//PdfPCell celdTotOta = new PdfPCell(new Phrase("TOTAL :   ", letravalorTot));
					//celdTotOta.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celdTotOta.HorizontalAlignment = Element.ALIGN_RIGHT;
					//celdTotOta.Colspan = 4;
					//tDetOT.AddCell(celdTotOta);

					//PdfPCell celdTotOt1a = new PdfPCell(new Phrase(Convert.ToDecimal(vOt1).ToString("####,##0.00"), letravalorTot));
					//celdTotOt1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celdTotOt1a.HorizontalAlignment = Element.ALIGN_RIGHT;
					//tDetOT.AddCell(celdTotOt1a);

					//PdfPCell celdTotOt2a = new PdfPCell(new Phrase(Convert.ToDecimal(vOt2).ToString("####,##0.00"), letravalorTot));
					//celdTotOt2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celdTotOt2a.HorizontalAlignment = Element.ALIGN_RIGHT;
					//tDetOT.AddCell(celdTotOt2a);

					//PdfPCell celdTotOt3a = new PdfPCell(new Phrase(Convert.ToDecimal(vOt3).ToString("####,##0.00") + "\n\n", letravalorTot));
					//celdTotOt3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celdTotOt3a.HorizontalAlignment = Element.ALIGN_RIGHT;
					//tDetOT.AddCell(celdTotOt3a);
					//Doc.Add(tDetOT);
					//Doc.Add(tDetOT2);
					//}
				}


			}

			Doc.Add(tDetOT);

			vOt1 = 0;
			vOt2 = 0;
			vOt3 = 0;

			for (int we = 0; we < dOt.Tables[0].Rows.Count; we++)
			{
				if (dOt.Tables[0].Rows[we]["DEB_CRE"].ToString().Trim().Equals("C"))
				{
					try
					{
						vOt1 = vOt1 + Convert.ToDecimal(dOt.Tables[0].Rows[we]["movi_total_efec"].ToString().Trim());//total efectivo
						vOt2 = vOt2 + Convert.ToDecimal(dOt.Tables[0].Rows[we]["movi_total_cheq"].ToString().Trim());//total cheques
						vOt3 = vOt3 + Convert.ToDecimal(dOt.Tables[0].Rows[we]["movi_total_transa"].ToString().Trim());//total de la transaccion
					}
					catch { }
				}
			}
			PdfPCell celdTotOt = new PdfPCell(new Phrase("TOTAL INGRESOS  :   ", letravalorTot));
			celdTotOt.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotOt.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotOt.Colspan = 4;
			tDetOT.AddCell(celdTotOt);

			PdfPCell celdTotOt1 = new PdfPCell(new Phrase(Convert.ToDecimal(vOt1).ToString("####,##0.00"), letravalorTot));
			celdTotOt1.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotOt1.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetOT.AddCell(celdTotOt1);

			PdfPCell celdTotOt2 = new PdfPCell(new Phrase(Convert.ToDecimal(vOt2).ToString("####,##0.00"), letravalorTot));
			celdTotOt2.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotOt2.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetOT.AddCell(celdTotOt2);

			PdfPCell celdTotOt3 = new PdfPCell(new Phrase(Convert.ToDecimal(vOt3).ToString("####,##0.00") + "\n\n", letravalorTot));
			celdTotOt3.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotOt3.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetOT.AddCell(celdTotOt3);





			decimal vOt4 = 0, vOt5 = 0, vOt6 = 0, contOtC1 = 0;

			for (int i = 0; i < dOt.Tables[0].Rows.Count; i++)
			{
				if (dOt.Tables[0].Rows[i]["DEB_CRE"].ToString().Trim().Equals("D"))
				{
					contOtC1 = contOtC1 + 1;

					PdfPCell celdOt16 = new PdfPCell(new Phrase("" + contOtC1, letravalor));
					celdOt16.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt16.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetOT1.AddCell(celdOt16);

					PdfPCell celdOt17 = new PdfPCell(new Phrase(dOt.Tables[0].Rows[i]["Transaccion"].ToString().Trim(), letravalor));
					celdOt17.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt17.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetOT1.AddCell(celdOt17);

					PdfPCell celdOt18 = new PdfPCell(new Phrase(dOt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celdOt18.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt18.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetOT1.AddCell(celdOt18);

					PdfPCell celdOt19 = new PdfPCell(new Phrase(Convert.ToDateTime(dOt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
					celdOt19.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt19.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetOT1.AddCell(celdOt19);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCal.AddCell(celd18a);

					PdfPCell celdOt20 = new PdfPCell(new Phrase(Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celdOt20.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt20.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetOT1.AddCell(celdOt20);

					PdfPCell celdOt21 = new PdfPCell(new Phrase(Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celdOt21.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt21.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetOT1.AddCell(celdOt21);

					PdfPCell celdOt22 = new PdfPCell(new Phrase(Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celdOt22.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt22.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetOT1.AddCell(celdOt22);

					PdfPCell celdOt23 = new PdfPCell(new Phrase(dOt.Tables[0].Rows[i]["movi_observac"].ToString().Trim(), letravalor));
					celdOt23.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOt23.HorizontalAlignment = Element.ALIGN_RIGHT;
					//tDetOT1.AddCell(celdOt23);

					try
					{
						vOt4 = vOt4 + Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						vOt5 = vOt5 + Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						vOt6 = vOt6 + Convert.ToDecimal(dOt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion
					}
					catch { }
				}
			}

			PdfPCell celdTotOt5 = new PdfPCell(new Phrase("TOTAL EGRESOS  :   ", letravalorTot));
			celdTotOt5.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotOt5.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotOt5.Colspan = 4;
			tDetOT1.AddCell(celdTotOt5);

			PdfPCell celdTotOt6 = new PdfPCell(new Phrase(Convert.ToDecimal(vOt4).ToString("###,##0.00"), letravalorTot));
			celdTotOt6.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotOt6.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetOT1.AddCell(celdTotOt6);

			PdfPCell celdTotOt7 = new PdfPCell(new Phrase(Convert.ToDecimal(vOt5).ToString("###,##0.00"), letravalorTot));
			celdTotOt7.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotOt7.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetOT1.AddCell(celdTotOt7);

			PdfPCell celdTotOt8 = new PdfPCell(new Phrase(Convert.ToDecimal(vOt6).ToString("###,##0.00") + "\n\n\n\n\n", letravalorTot));
			celdTotOt8.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotOt8.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetOT1.AddCell(celdTotOt8);


			decimal ValorIgresos = Convert.ToDecimal(txtAperEfectivo.Text) + v1 + vApo1 + vEnc1 + vOt1;
			decimal ValorEgresos = v4 + vOt4;
			decimal ValorTotCheques = (v2 + vOt2 +v5 + vOt5);
			decimal ValorTotGeneral = (ValorIgresos - ValorEgresos);


			PdfPCell celdTotG = new PdfPCell(new Phrase("TOTAL INGRESOS  ==============> ", letravalorTot));
			celdTotG.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG.HorizontalAlignment = Element.ALIGN_LEFT;
			celdTotG.Colspan = 3;
			tDetOT1.AddCell(celdTotG);

			PdfPCell celdTotG1 = new PdfPCell(new Phrase("$ " + Convert.ToDecimal(ValorIgresos).ToString("###,##0.00"), letravalorTot));
			celdTotG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG1.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotG1.Colspan = 2;
			tDetOT1.AddCell(celdTotG1);

			PdfPCell celdTotG1a = new PdfPCell(new Phrase("", letravalorTot));
			celdTotG1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG1a.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotG1a.Colspan = 3;
			tDetOT1.AddCell(celdTotG1a);

			PdfPCell celdTotG2 = new PdfPCell(new Phrase("TOTAL EGRESOS    ==============> ", letravalorTot));
			celdTotG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG2.HorizontalAlignment = Element.ALIGN_LEFT;
			celdTotG2.Colspan = 3;
			tDetOT1.AddCell(celdTotG2);

			PdfPCell celdTotG3 = new PdfPCell(new Phrase("$ " + Convert.ToDecimal(ValorEgresos).ToString("###,##0.00"), letravalorTot));
			celdTotG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG3.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotG3.Colspan = 2;
			tDetOT1.AddCell(celdTotG3);

			PdfPCell celdTotG3a = new PdfPCell(new Phrase("", letravalorTot));
			celdTotG3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG3a.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotG3a.Colspan = 3;
			tDetOT1.AddCell(celdTotG3a);

			PdfPCell celdTotG4 = new PdfPCell(new Phrase("TOTAL CHEQUES   ==============> ", letravalorTot));
			celdTotG4.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG4.HorizontalAlignment = Element.ALIGN_LEFT;
			celdTotG4.Colspan = 3;
			tDetOT1.AddCell(celdTotG4);

			PdfPCell celdTotG5 = new PdfPCell(new Phrase("$ " + Convert.ToDecimal(ValorTotCheques).ToString("###,##0.00"), letravalorTot));
			celdTotG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG5.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotG5.Colspan = 2;
			tDetOT1.AddCell(celdTotG5);

			PdfPCell celdTotG5a = new PdfPCell(new Phrase("", letravalorTot));
			celdTotG5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG5a.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotG5a.Colspan = 3;
			tDetOT1.AddCell(celdTotG5a);


			PdfPCell celdTotG6 = new PdfPCell(new Phrase("TOTAL GENERAL   ==============> ", letravalorTot));
			celdTotG6.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG6.HorizontalAlignment = Element.ALIGN_LEFT;
			celdTotG6.Colspan = 3;
			tDetOT1.AddCell(celdTotG6);

			PdfPCell celdTotG7 = new PdfPCell(new Phrase("$ " + Convert.ToDecimal(ValorTotGeneral).ToString("###,##0.00"), letravalorTot));
			celdTotG7.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG7.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotG7.Colspan = 2;
			tDetOT1.AddCell(celdTotG7);

			PdfPCell celdTotG7a = new PdfPCell(new Phrase("\n\n", letravalorTot));
			celdTotG7a.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celdTotG7a.HorizontalAlignment = Element.ALIGN_RIGHT;
			celdTotG7a.Colspan = 3;
			tDetOT1.AddCell(celdTotG7a);

			Doc.Add(tDetOT1);

			PdfPTable tTResumen = new PdfPTable(2);
			tTResumen.WidthPercentage = 100;
			tTResumen.TotalWidth = page.Width - 90;
			//tfinf3.LockedWidth = true;
			tTResumen.HorizontalAlignment = 1;
			float[] widtTResumen = new float[] { .5f, .2f };
			tTResumen.SetWidths(widtTResumen);


			PdfPTable tTResumen1 = new PdfPTable(7);
			tTResumen1.WidthPercentage = 100;
			tTResumen1.TotalWidth = page.Width - 90;
			//tfinf3.LockedWidth = true;
			tTResumen1.HorizontalAlignment = 1;
			float[] widtTResumen1 = new float[] { .08f, .2f, .1f, .08f, .1f, .1f, .1f };
			tTResumen1.SetWidths(widtTResumen1);


			PdfPTable tTResumen2 = new PdfPTable(7);
			tTResumen2.WidthPercentage = 100;
			tTResumen2.TotalWidth = page.Width - 90;
			//tfinf3.LockedWidth = true;
			tTResumen2.HorizontalAlignment = 1;
			float[] widtTResumen2 = new float[] { .08f, .2f, .1f, .08f, .1f, .1f, .1f };
			tTResumen2.SetWidths(widtTResumen2);

			PdfPTable tCabTrf = new PdfPTable(8);
			tCabTrf.WidthPercentage = 100;
			tCabTrf.TotalWidth = page.Width - 90;
			//tCabTrf.LockedWidth = true;
			tCabTrf.HorizontalAlignment = 0;
			float[] widthsTrf = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tCabTrf.SetWidths(widthsTrf);

			PdfPTable tDetCalTrf = new PdfPTable(8);
			tDetCalTrf.WidthPercentage = 100;
			tDetCalTrf.TotalWidth = page.Width - 90;
			//tDetCalTrf.LockedWidth = true;
			tDetCalTrf.HorizontalAlignment = 0;
			float[] widthsDTrf = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tDetCalTrf.SetWidths(widthsDTrf);

			//********************resumen transacciones que no afectan efectivo*****************************
			PdfPCell cRes = new PdfPCell(new Phrase("TRANSACCIONES NO AFECTAN EFECTIVO", letravalorTot));
			cRes.BorderColor = iTextSharp.text.BaseColor.WHITE;
			cRes.HorizontalAlignment = Element.ALIGN_CENTER;
			cRes.Colspan = 7;
			tTResumen.AddCell(cRes);

			Doc.Add(tTResumen);


			decimal CabTrf = 0, v1Trf = 0, v2Trf = 0, v3Trf = 0, contTrf = 0;
			string codConcepOTA = "";

			///TRANSFERENCIAS
			for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
			{

				if ((dt.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString().Trim().Equals("3") && dt.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString().Trim().Equals("3"))
				 || (dt.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString().Trim().Equals("4") && dt.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString().Trim().Equals("4"))
				 || (dt.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString().Trim().Equals("4") && dt.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString().Trim().Equals("2"))
					&& dt.Tables[0].Rows[i]["AFECTA_CAJA"].ToString().Trim().Equals("N"))
				{
					contTrf = contTrf + 1;

					if (CabTrf == 0)
					{
						PdfPCell celdtitAH = new PdfPCell(new Phrase("TRANSACCIONES: TRANSFERENCIAS\n", letravalor));
						celdtitAH.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdtitAH.HorizontalAlignment = Element.ALIGN_LEFT;
						celdtitAH.Colspan = 8;
						tCabTrf.AddCell(celdtitAH);

						PdfPCell celdOrden = new PdfPCell(new Phrase("Orden", letravalor));
						celdOrden.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celdOrden.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabTrf.AddCell(celdOrden);

						PdfPCell celd6 = new PdfPCell(new Phrase("Cod.Socio", letravalor));
						celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd6.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabTrf.AddCell(celd6);
						PdfPCell celd7 = new PdfPCell(new Phrase("Nombre", letravalor));
						celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd7.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabTrf.AddCell(celd7);
						PdfPCell celd8 = new PdfPCell(new Phrase("# Comprob", letravalor));
						celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd8.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabTrf.AddCell(celd8);
						//PdfPCell celd8a = new PdfPCell(new Phrase("Cod.Movi", letravalor));
						//celd8a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd8a.HorizontalAlignment = Element.ALIGN_CENTER;
						//tCabTrf.AddCell(celd8a);
						//PdfPCell celd9 = new PdfPCell(new Phrase("Transacción", letravalor));
						//celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd9.HorizontalAlignment = Element.ALIGN_CENTER;
						// tCabTrf.AddCell(celd9);
						PdfPCell celd10 = new PdfPCell(new Phrase("Hora", letravalor));
						celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd10.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabTrf.AddCell(celd10);
						PdfPCell celd11 = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
						celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd11.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabTrf.AddCell(celd11);
						PdfPCell celd12 = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
						celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd12.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabTrf.AddCell(celd12);
						PdfPCell celd13 = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
						celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd13.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabTrf.AddCell(celd13);

						Doc.Add(tCabTrf);
						CabTrf = 1;

					}

					PdfPCell celdOrdC = new PdfPCell(new Phrase("" + contTrf, letravalor));
					celdOrdC.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOrdC.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCalTrf.AddCell(celdOrdC);

					PdfPCell celd16 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_socio"].ToString().Trim(), letravalor));
					celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd16.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalTrf.AddCell(celd16);

					PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["socio"].ToString().Trim(), letravalor));
					celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd17.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalTrf.AddCell(celd17);
					PdfPCell celd18 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd18.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCalTrf.AddCell(celd18);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCalTrf.AddCell(celd18a);

					PdfPCell celd19 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["transaccion"].ToString().Trim(), letravalor));
					celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd19.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetCalTrf.AddCell(celd19);
					PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
					celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd20.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCalTrf.AddCell(celd20);
					PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalTrf.AddCell(celd21);
					PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalTrf.AddCell(celd22);
					PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCalTrf.AddCell(celd23);

					try
					{
						v1Trf = v1Trf + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						v2Trf = v2Trf + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						v3Trf = v3Trf + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion


					}
					catch { }

				}

			}


			PdfPCell celd24tr = new PdfPCell(new Phrase("TOTAL TRANSFERENCIAS : ", letravalorTot));
			celd24tr.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd24tr.HorizontalAlignment = Element.ALIGN_RIGHT;
			celd24tr.Colspan = 5;
			tDetCalTrf.AddCell(celd24tr);

			PdfPCell celd25tr = new PdfPCell(new Phrase(Convert.ToDecimal(v1Trf).ToString("###,##0.00"), letravalorTot));
			celd25tr.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd25tr.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalTrf.AddCell(celd25tr);

			PdfPCell celd26tr = new PdfPCell(new Phrase(Convert.ToDecimal(v2Trf).ToString("###,##0.00"), letravalorTot));
			celd26tr.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd26tr.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalTrf.AddCell(celd26tr);

			PdfPCell celd27tr = new PdfPCell(new Phrase(Convert.ToDecimal(v3Trf).ToString("###,##0.00") + "\n\n", letravalorTot));
			celd27tr.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd27tr.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCalTrf.AddCell(celd27tr);

			Doc.Add(tDetCalTrf);

			///NOTAS DE DEBITO NO AFECTA A CAJA
			///
			PdfPTable tCabND = new PdfPTable(8);
			tCabND.WidthPercentage = 100;
			tCabND.TotalWidth = page.Width - 90;
			//tCabND.LockedWidth = true;
			tCabND.HorizontalAlignment = 0;
			float[] widthsND = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tCabND.SetWidths(widthsND);

			PdfPTable tDetND = new PdfPTable(8);
			tDetND.WidthPercentage = 100;
			tDetND.TotalWidth = page.Width - 90;
			//tDetND.LockedWidth = true;
			tDetND.HorizontalAlignment = 0;
			float[] widthstDetND = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tDetND.SetWidths(widthstDetND);

			decimal CabND = 0, v1ND = 0, v2ND = 0, v3ND = 0, contND = 0;

			for (int i = 0; i < dt.Tables[0].Rows.Count; i++) 
			{

				if ((dt.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString().Trim().Equals("4") && dt.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString().Trim().Equals("3"))
					|| (dt.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString().Trim().Equals("4") && dt.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString().Trim().Equals("6"))
					|| (dt.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString().Trim().Equals("4") && dt.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString().Trim().Equals("125"))
					&& dt.Tables[0].Rows[i]["AFECTA_CAJA"].ToString().Trim().Equals("N"))
				{
					contND = contND + 1;

					if (CabND == 0)
					{
						PdfPCell celdtitAH = new PdfPCell(new Phrase("TRANSACCIONES: NOTAS DE DÉBITO\n", letravalor));
						celdtitAH.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdtitAH.HorizontalAlignment = Element.ALIGN_LEFT;
						celdtitAH.Colspan = 8;
						tCabND.AddCell(celdtitAH);

						PdfPCell celdOrden = new PdfPCell(new Phrase("Orden", letravalor));
						celdOrden.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celdOrden.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabND.AddCell(celdOrden);

						PdfPCell celd6 = new PdfPCell(new Phrase("Cod.Socio", letravalor));
						celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd6.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabND.AddCell(celd6);
						PdfPCell celd7 = new PdfPCell(new Phrase("Nombre", letravalor));
						celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd7.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabND.AddCell(celd7);
						PdfPCell celd8 = new PdfPCell(new Phrase("# Comprob", letravalor));
						celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd8.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabND.AddCell(celd8);
						//PdfPCell celd8a = new PdfPCell(new Phrase("Cod.Movi", letravalor));
						//celd8a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd8a.HorizontalAlignment = Element.ALIGN_CENTER;
						//tCabND.AddCell(celd8a);
						//PdfPCell celd9 = new PdfPCell(new Phrase("Transacción", letravalor));
						//celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd9.HorizontalAlignment = Element.ALIGN_CENTER;
						// tCabND.AddCell(celd9);
						PdfPCell celd10 = new PdfPCell(new Phrase("Hora", letravalor));
						celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd10.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabND.AddCell(celd10);
						PdfPCell celd11 = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
						celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd11.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabND.AddCell(celd11);
						PdfPCell celd12 = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
						celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd12.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabND.AddCell(celd12);
						PdfPCell celd13 = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
						celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd13.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabND.AddCell(celd13);

						Doc.Add(tCabND);
						CabND = 1;

					}

					PdfPCell celdOrdC = new PdfPCell(new Phrase("" + contND, letravalor));
					celdOrdC.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOrdC.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetND.AddCell(celdOrdC);

					PdfPCell celd16 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_socio"].ToString().Trim(), letravalor));
					celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd16.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetND.AddCell(celd16);

					PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["socio"].ToString().Trim(), letravalor));
					celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd17.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetND.AddCell(celd17);
					PdfPCell celd18 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd18.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetND.AddCell(celd18);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetND.AddCell(celd18a);

					PdfPCell celd19 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["transaccion"].ToString().Trim(), letravalor));
					celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd19.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetND.AddCell(celd19);
					PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
					celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd20.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetND.AddCell(celd20);
					PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetND.AddCell(celd21);
					PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetND.AddCell(celd22);
					PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetND.AddCell(celd23);

					try
					{
						v1ND = v1ND + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						v2ND = v2ND + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						v3ND = v3ND + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion


					}
					catch { }

				}

			}


			PdfPCell celd24ND = new PdfPCell(new Phrase("TOTAL N/D : ", letravalorTot));
			celd24ND.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd24ND.HorizontalAlignment = Element.ALIGN_RIGHT;
			celd24ND.Colspan = 5;
			tDetND.AddCell(celd24ND);

			PdfPCell celd25ND = new PdfPCell(new Phrase(Convert.ToDecimal(v1ND).ToString("###,##0.00"), letravalorTot));
			celd25ND.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd25ND.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetND.AddCell(celd25ND);

			PdfPCell celd26ND = new PdfPCell(new Phrase(Convert.ToDecimal(v2ND).ToString("###,##0.00"), letravalorTot));
			celd26ND.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd26ND.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetND.AddCell(celd26ND);

			PdfPCell celd27ND = new PdfPCell(new Phrase(Convert.ToDecimal(v3ND).ToString("###,##0.00") + "\n\n", letravalorTot));
			celd27ND.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd27ND.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetND.AddCell(celd27ND);

			Doc.Add(tDetND);


			///N/C ANULACION DE CHEQUES NO AFECTA A CAJA
			///
			PdfPTable tCabCHQ = new PdfPTable(8);
			tCabCHQ.WidthPercentage = 100;
			tCabCHQ.TotalWidth = page.Width - 90;
			//tCabND.LockedWidth = true;
			tCabCHQ.HorizontalAlignment = 0;
			float[] widthsCHQ = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tCabCHQ.SetWidths(widthsCHQ);

			PdfPTable tDetCHQ = new PdfPTable(8);
			tDetCHQ.WidthPercentage = 100;
			tDetCHQ.TotalWidth = page.Width - 90;
			//tDetND.LockedWidth = true;
			tDetCHQ.HorizontalAlignment = 0;
			float[] widthstDetCHQ = new float[] { .05f, .08f, .4f, .08f, .1f, .1f, .1f, .1f };
			tDetCHQ.SetWidths(widthstDetCHQ);

			decimal CabCHQ = 0, v1CHQ = 0, v2CHQ = 0, v3CHQ = 0, contCHQ = 0;

			for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
			{

				if (dt.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString().Trim().Equals("3") && dt.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString().Trim().Equals("43")
					&& dt.Tables[0].Rows[i]["AFECTA_CAJA"].ToString().Trim().Equals("N"))
				{
					contCHQ = contCHQ + 1;

					if (CabCHQ == 0)
					{
						PdfPCell celdtitAH = new PdfPCell(new Phrase("TRANSACCIONES: NOTAS DE CRÉDITO\n", letravalor));
						celdtitAH.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celdtitAH.HorizontalAlignment = Element.ALIGN_LEFT;
						celdtitAH.Colspan = 8;
						tCabCHQ.AddCell(celdtitAH);

						PdfPCell celdOrden = new PdfPCell(new Phrase("Orden", letravalor));
						celdOrden.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celdOrden.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCHQ.AddCell(celdOrden);

						PdfPCell celd6 = new PdfPCell(new Phrase("Cod.Socio", letravalor));
						celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd6.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCHQ.AddCell(celd6);
						PdfPCell celd7 = new PdfPCell(new Phrase("Nombre", letravalor));
						celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd7.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCHQ.AddCell(celd7);
						PdfPCell celd8 = new PdfPCell(new Phrase("# Comprob", letravalor));
						celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd8.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCHQ.AddCell(celd8);
						//PdfPCell celd8a = new PdfPCell(new Phrase("Cod.Movi", letravalor));
						//celd8a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd8a.HorizontalAlignment = Element.ALIGN_CENTER;
						//tCabND.AddCell(celd8a);
						//PdfPCell celd9 = new PdfPCell(new Phrase("Transacción", letravalor));
						//celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						//celd9.HorizontalAlignment = Element.ALIGN_CENTER;
						// tCabND.AddCell(celd9);
						PdfPCell celd10 = new PdfPCell(new Phrase("Hora", letravalor));
						celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd10.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCHQ.AddCell(celd10);
						PdfPCell celd11 = new PdfPCell(new Phrase("Tot.Efectivo", letravalor));
						celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd11.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCHQ.AddCell(celd11);
						PdfPCell celd12 = new PdfPCell(new Phrase("Tot.Cheque", letravalor));
						celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd12.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCHQ.AddCell(celd12);
						PdfPCell celd13 = new PdfPCell(new Phrase("Tot.Transacción", letravalor));
						celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd13.HorizontalAlignment = Element.ALIGN_CENTER;
						tCabCHQ.AddCell(celd13);

						Doc.Add(tCabCHQ);
						CabCHQ = 1;

					}

					PdfPCell celdOrdC = new PdfPCell(new Phrase("" + contCHQ, letravalor));
					celdOrdC.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celdOrdC.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCHQ.AddCell(celdOrdC);

					PdfPCell celd16 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_socio"].ToString().Trim(), letravalor));
					celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd16.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCHQ.AddCell(celd16);

					PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["socio"].ToString().Trim(), letravalor));
					celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd17.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCHQ.AddCell(celd17);
					PdfPCell celd18 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["movi_numero_comprob"].ToString().Trim(), letravalor));
					celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd18.HorizontalAlignment = Element.ALIGN_LEFT;
					tDetCHQ.AddCell(celd18);
					//PdfPCell celd18a = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["codigo_movimiento"].ToString().Trim(), letravalor));
					//celd18a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					//celd18a.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetND.AddCell(celd18a);

					PdfPCell celd19 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["transaccion"].ToString().Trim(), letravalor));
					celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd19.HorizontalAlignment = Element.ALIGN_LEFT;
					//tDetND.AddCell(celd19);
					PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("HH:mm:ss"), letravalor));
					celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd20.HorizontalAlignment = Element.ALIGN_CENTER;
					tDetCHQ.AddCell(celd20);
					PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCHQ.AddCell(celd21);
					PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCHQ.AddCell(celd22);
					PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim()).ToString("###,##0.00"), letravalor));
					celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
					tDetCHQ.AddCell(celd23);

					try
					{
						v1CHQ = v1CHQ + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_efec"].ToString().Trim());//total efectivo
						v2CHQ = v2CHQ + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_cheq"].ToString().Trim());//total cheques
						v3CHQ = v3CHQ + Convert.ToDecimal(dt.Tables[0].Rows[i]["movi_total_transa"].ToString().Trim());//total de la transaccion


					}
					catch { }

				}

			}


			PdfPCell celd24CHQ = new PdfPCell(new Phrase("TOTAL N/C : ", letravalorTot));
			celd24CHQ.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd24CHQ.HorizontalAlignment = Element.ALIGN_RIGHT;
			celd24CHQ.Colspan = 5;
			tDetCHQ.AddCell(celd24CHQ);

			PdfPCell celd25CHQ = new PdfPCell(new Phrase(Convert.ToDecimal(v1CHQ).ToString("###,##0.00"), letravalorTot));
			celd25CHQ.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd25CHQ.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCHQ.AddCell(celd25CHQ);

			PdfPCell celd26CHQ = new PdfPCell(new Phrase(Convert.ToDecimal(v2CHQ).ToString("###,##0.00"), letravalorTot));
			celd26CHQ.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd26CHQ.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCHQ.AddCell(celd26CHQ);

			PdfPCell celd27CHQ = new PdfPCell(new Phrase(Convert.ToDecimal(v3CHQ).ToString("###,##0.00") + "\n\n", letravalorTot));
			celd27CHQ.BorderColor = iTextSharp.text.BaseColor.WHITE;
			celd27CHQ.HorizontalAlignment = Element.ALIGN_RIGHT;
			tDetCHQ.AddCell(celd27CHQ);

			Doc.Add(tDetCHQ);

			//********************FIN DETALLE*****************************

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
		}
		catch (Exception ex)
		{
		
			(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA CALCULADA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
			if (sMensajeErrorAUDI.Length == 0)
			{
				OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TABLA CALCULADA");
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