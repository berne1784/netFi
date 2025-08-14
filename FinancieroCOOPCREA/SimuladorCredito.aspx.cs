using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCredito;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using System.IO;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeValidacion;

public partial class SimuladorCredito : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sUser, sPassword, sServidor;
    const string CODIGO_OPCION = "SimuladorCredito";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //VerificaConexion();

            //if (sServidor.Length == 0)
            //{
            //    Conexion();
            //}

            CargarGrupos();
            cargarProductos();
            CargarFrePago();
        }
    }

    void VerificaConexion()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            sServidor = objGen.SServidor;
        }
        catch
        {
            sServidor = "";
        }

        try
        {
            sUser = objGen.SUser;
        }
        catch
        {
            sUser = "";
        }

        try
        {
            sPassword = objGen.SPassword;
        }
        catch
        {
            sPassword = "";
        }

    }

    void Conexion()
    {
        sUser = "CACEL";
        sPassword = "CACEL";
        sServidor = "OFICINA";

        objGeneral obj = new objGeneral(sUser, sPassword, sServidor);
        Session.Add("servidor", obj);
    }

    private void Secuencia(out string Error)
    {
        try
        {
            Error = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsSolicitudCredito(objGen)).CargarDatosSqlCredito("SELECT SEC_SIMULADOR_CREDITO.NEXTVAL SECUENCIA FROM DUAL", out sError));
            if (sError.Length == 0)
            {
                lblSecuencia.Text = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                Error = "ERROR : GENERAR SECUENCIA <br>" + sError;
                return;
            }
        }
        catch (Exception ex)
        {
            Error = "Exception : GENERAR SECUENCIA <br>" + ex;
            return;
        }
    }

    void TEA_TIR()
    {
        try
        {
            string Fecha, TEA, TIR, sPV_Error;

            Fecha = System.DateTime.Now.ToString("dd/MM/yyyy");

            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsSolicitudCredito(objGen)).CargarDatosTEA(txtCantSolSocio.Text, Fecha, cmbProducto.SelectedValue, txtTasaInteres.Text, txtNumCuotas.Text, lblSecuencia.Text, out TEA, out TIR, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    txtTasaEfecAnual.Text = TEA;
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : TEA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : TEA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TEA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TEA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TEA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TEA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarGrupos()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsSolicitudCredito(objGen)).Cargar_Grupos("1", out sError);
            if (sError.Length == 0)
            {
                //ViewState.Add("DTS_Producto", dt.Tables[0]);
                ddlGrupoCredito.DataTextField = "descripcion_grupo";
                ddlGrupoCredito.DataValueField = "codigo_grupo";
                ddlGrupoCredito.DataSource = dt.Tables[0];
                ddlGrupoCredito.DataBind();
                ddlGrupoCredito_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR GRUPOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR GRUPOS");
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
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR GRUPOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR GRUPOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    void cargarProductos()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsSolicitudCredito(objGen)).CargaP_PRODUCTOS_Simulador("1", "1", lblCodGrupo.Text, "1", out sError);
            if (sError.Length == 0)
            {
                ViewState.Add("DTS_Producto", dt.Tables[0]);
                cmbProducto.DataTextField = "descripcion";
                cmbProducto.DataValueField = "codigo_producto";
                cmbProducto.DataSource = dt.Tables[0];
                cmbProducto.DataBind();
                //cmbProducto_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PRODUCTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PRODUCTO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PRODUCTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarFrePago()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsSolicitudCredito(objGen)).CargaP_PERIODICIDAD("1", out sError);
            if (sError.Length == 0)
            {
                ViewState.Add("DTS_Periosidad", dt1.Tables[0]);
                cmbMeses.DataValueField = "codigo";
                cmbMeses.DataTextField = "descripcion";
                cmbMeses.DataSource = dt1.Tables[0];
                cmbMeses.SelectedIndex = 0;
                cmbMeses.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : FRECUENCIA DE PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : FRECUENCIA DE PAGO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FRECUENCIA DE PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FRECUENCIA DE PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    r2d2 r = new r2d2();
    protected void cmdImprimir_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;

            if (sIP == "::1")
            {
                sIP = "127.0.0.1";
            }

            string fic = r.pathTemp + @"temp\Tabla_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            /////**************INICIO CABECERA******************************

            //******NOMBRE DE LA EMPRESA*******
            /*iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
            (((objUsario)Session["usuarios"]).SNomEmp, iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
            p1.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p1.Font.IsBold();
            p1.Add(c1);

            Doc.Add(p1);*/
            //********TITULO*******
            iTextSharp.text.Chunk c2 = new iTextSharp.text.Chunk
            ("TABLA DE AMORTIZACIÓN", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
            p2.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p2.Font.IsBold();
            p2.Add(c2);
            Doc.Add(p2);

            iTextSharp.text.Chunk c3 = new iTextSharp.text.Chunk
            ("Monto Solicitado " + txtCantSolSocio.Text + "\n" +
             "Tipo de Credito : " + cmbProducto.SelectedItem + "\n" +
             "Plazo en Meses : " + txtPlazoMeses.Text + "\n" +
             "Frecuencia de Pago : " + cmbMeses.SelectedItem + "\n" +
             "Número de Cuotas : " + txtNumCuotas.Text + "\n" +
             "Tasa de Interes : " + txtTasaInteres.Text + "\n" +
             "Tasa Efectiva Anual : " + txtTasaEfecAnual.Text + "\n"+
             "Tipo Tabla : " + cmbTablaArmotizada.SelectedItem, iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
            p3.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            p3.Font.IsBold();
            p3.Add(c3);
            Doc.Add(p3);
            //************************FIN CABECERA***********************

            iTextSharp.text.Chunk c4 = new iTextSharp.text.Chunk
            ("------------------------------------------------------------------------------------------------------------------------------------------" + "\n" +
            "Orden         F.Pago              Saldo            Capital           Interés           Pago          Rubros         Total" + "\n" +
            "-------------------------------------------------------------------------------------------------------------------------------------------", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.NORMAL));
            iTextSharp.text.Paragraph p4 = new iTextSharp.text.Paragraph();
            p4.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            p4.Font.IsBold();
            p4.Add(c4);
            Doc.Add(p4);
            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
            for (int i = 0; i < grdTablaAmortizacion.Rows.Count; i++)
            {
                iTextSharp.text.Chunk c5 = new iTextSharp.text.Chunk
                (t.igualaDer(grdTablaAmortizacion.Rows[i].Cells[0].Text, 15) +
                    t.igualaDer(Convert.ToDateTime(grdTablaAmortizacion.Rows[i].Cells[1].Text).ToShortDateString(), 17) +//17
                    t.igualaDer(Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[2].Text).ToString("###,##0.00").PadLeft(8, ' '), 17) +
                    t.igualaDer(Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[3].Text).ToString("###,##0.00").PadLeft(8, ' '), 17) +
                    t.igualaDer(Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[4].Text).ToString("###,##0.00").PadLeft(8, ' '), 17)/*13*/ +
                    t.igualaDer(Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[5].Text).ToString("###,##0.00").PadLeft(8, ' '), 15) +//13
                    t.igualaDer(Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[6].Text).ToString("###,##0.00").PadLeft(8, ' '), 15)/*9*/ +
                                Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[7].Text).ToString("###,##0.00").PadLeft(8, ' '), iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.NORMAL));
                iTextSharp.text.Paragraph p5 = new iTextSharp.text.Paragraph();
                p5.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p5.Font.IsBold();
                p5.Add(c5);

                Doc.Add(p5);

                try
                {
                    v1 = v1 + Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[3].Text);
                    v2 = v2 + Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[4].Text);
                    v3 = v3 + Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[5].Text);
                    v4 = v4 + Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[6].Text);
                    v5 = v5 + Convert.ToDecimal(grdTablaAmortizacion.Rows[i].Cells[7].Text);


                }
                catch { }

            }


            iTextSharp.text.Chunk c6 = new iTextSharp.text.Chunk
            ("------------------------------------------------------------------------------------------------------------------------------------------" + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.NORMAL));
            iTextSharp.text.Paragraph p6 = new iTextSharp.text.Paragraph();
            p6.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            p6.Font.IsBold();
            p6.Add(c6);
            Doc.Add(p6);

            iTextSharp.text.Chunk c7 = new iTextSharp.text.Chunk
            (t.igualaDer(" ", 65) + t.igualaDer(v1.ToString("###,##0.00").PadLeft(8, ' '), 15) +
             t.igualaDer(v2.ToString("###,##0.00").PadLeft(8, ' '), 15) +
             t.igualaDer(v3.ToString("###,##0.00").PadLeft(8, ' '), 14)/*13*/ +
             t.igualaDer(v4.ToString("###,##0.00").PadLeft(8, ' '), 15)/*10*/ + v5.ToString("###,###.00").PadLeft(8, ' '),
             iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.NORMAL));
            iTextSharp.text.Paragraph p7 = new iTextSharp.text.Paragraph();
            p7.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            p7.Font.IsBold();
            p7.Add(c7);
            Doc.Add(p7);


            //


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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA DE AMORTIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TABLA DE AMORTIZACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdRegresar_Click(object sender, EventArgs e)
    {

    }
    protected void cmdTablaAmortizacion_Click(object sender, EventArgs e)
    {
        if (txtCantSolSocio.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Cantidad Solicitada...", "TABLA DE AMORTIZACIÓN");
            return;
        }

        if (txtPlazoMeses.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar Plazo en Meses...", "TABLA DE AMORTIZACIÓN");
            return;
        }

        string sPlazoMeses, sPerGraciaDev;
        if (txtPlazoMeses.Text.Trim().Equals("0") && lblperiodicidad.Text.Equals("VC") && txtNumCuotas.Text.Equals("1"))
        {
            sPlazoMeses = "1";
        }
        else
        {
            sPlazoMeses = txtPlazoMeses.Text;
        }
        string ErrorSec;
        Secuencia(out ErrorSec);
        if (ErrorSec.Length != 0)
        {
            OKMessageBox1.ShowMessage(ErrorSec);
            return;
        }

        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_TABLAS("1", "1", "1", "1", lblSecuencia.Text, txtTasaInteres.Text, txtNumCuotas.Text, lblnumDias.Text, sPlazoMeses,
                                        txtCantSolSocio.Text, cmbProducto.SelectedValue, "S", "0", "0", cmbTablaArmotizada.SelectedValue.ToString(),
                                        "0", "0", DateTime.Today.ToString(clsVariables.SFormatoFecha), "1", out sPerGraciaDev, out sError);

        if (sError.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERA TABLA AMORTIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERA TABLA AMORTIZACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        TEA_TIR();
        grdTablaAmortizacion.DataSource = dt.Tables[1];
        grdTablaAmortizacion.DataBind();

        Double dCapitalAmort = 0, dInteresAmort = 0, dPagoAmort = 0, dRubrosAmort = 0, dTotalAmort = 0;
        string capital, interes, pago, rubros, total;

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            dCapitalAmort += Convert.ToDouble(dt.Tables[1].Rows[i]["capital"].ToString());
            dInteresAmort += Convert.ToDouble(dt.Tables[1].Rows[i]["interes"].ToString());
            dPagoAmort += Convert.ToDouble(dt.Tables[1].Rows[i]["pago"].ToString());
            dRubrosAmort += Convert.ToDouble(dt.Tables[1].Rows[i]["rubros"].ToString());
            dTotalAmort += Convert.ToDouble(dt.Tables[1].Rows[i]["total"].ToString());
        }

        capital = dCapitalAmort.ToString();
        interes = dInteresAmort.ToString();
        pago = dPagoAmort.ToString();
        rubros = dRubrosAmort.ToString();
        total = dTotalAmort.ToString();

        txtCapitalAmortizacion.Text = "" + decimal.Round(Convert.ToDecimal(capital.ToString()), 2);
        txtInteresAmortizacion.Text = "" + decimal.Round(Convert.ToDecimal(interes.ToString()), 2);
        txPagoAmortizacion.Text = "" + decimal.Round(Convert.ToDecimal(pago.ToString()), 2);
        txtRubrosAmortizacion.Text = "" + decimal.Round(Convert.ToDecimal(rubros.ToString()), 2);
        txtTotalAmortizacion.Text = "" + decimal.Round(Convert.ToDecimal(total.ToString()), 2);

    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {

    }
    protected void cmbMeses_SelectedIndexChanged(object sender, EventArgs e)
    {

        DataTable dtP = (DataTable)ViewState["DTS_Periosidad"];
        lblperiodicidad.Text = dtP.Rows[cmbMeses.SelectedIndex]["codigo"].ToString();
        lblnumDias.Text = dtP.Rows[cmbMeses.SelectedIndex]["dias"].ToString();
        if (txtPlazoMeses.Text.Trim().Length > 0)
        {
            if (lblperiodicidad.Text.Equals("VC"))
                txtNumCuotas.Text = "1";
            else
                txtNumCuotas.Text = ((Convert.ToDecimal(txtPlazoMeses.Text) * 30) / Convert.ToDecimal(lblnumDias.Text)).ToString();
        }
        else
            txtNumCuotas.Text = "";

    }
    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void txtInteresAmortizacion_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtTotalAmortizacion_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtPlazoMeses_TextChanged(object sender, EventArgs e)
    {
        cmbMeses.SelectedValue = "ME";
        cmbMeses_SelectedIndexChanged(null, null);

        if (txtPlazoMeses.Text.Trim().Length == 0)
        {
        }
        else
        {
            try
            {
                if (txtPlazoMeses.Text.Trim().Length != 0)
                {
                    string sPVError1;
                    DataSet dtVC = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ValidarCupoCredito(cmbProducto.SelectedValue, txtCantSolSocio.Text, txtPlazoMeses.Text, out sPVError1, out sError);
                    if (sError.Length != 0)
                    {
                      
                        cmdTablaAmortizacion.Enabled = false;

                       

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CUPO CREDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CUPO CREDITO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    else
                    {
                        cmdTablaAmortizacion.Enabled = true;
                    }
                    if (sPVError1.Length != 0)
                    {
                       
                        cmdTablaAmortizacion.Enabled = false;

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA CUPO CREDITO", sPVError1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA CUPO CREDITO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    else
                    {
                        cmdTablaAmortizacion.Enabled = true;
                    }
                }

                string sPVError, sTasaInteres, sMora;
                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_CONFIGURACION_PRODUCTO_CRED("0","1", "1", cmbProducto.SelectedValue, "0", txtCantSolSocio.Text, txtPlazoMeses.Text, "P", out sTasaInteres, out sMora, out sPVError, out sError);
                if (sPVError.Length == 0)
                {
                    if (lblperiodicidad.Text.ToString().Trim().Equals("VC") && txtPlazoMeses.Text == "0")
                    {
                        txtNumCuotas.Text = "1";

                    }
                    else
                    {
                        txtNumCuotas.Text = ((Convert.ToDecimal(txtPlazoMeses.Text) * 30) / Convert.ToDecimal(lblnumDias.Text)).ToString();
                    }

                    txtTasaInteres.Text = sTasaInteres;
                    /* txtMora.Text = sMora;
                     grdImpuestos.DataSource = dt.Tables[0];
                     grdImpuestos.DataBind();
                     Panel3.Style.Add("display", ""); */

                }
                else
                {
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CONFIGURACION PRODUCTO CREDITO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CONFIGURACION PRODUCTO CREDITO");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONFIGURACION PRODUCTO CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONFIGURACION PRODUCTO CREDITO");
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
    protected void txtNumCuotas_TextChanged(object sender, EventArgs e)
    {

    }

    protected void grdTablaAmortizacion_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void txtCantSolSocio_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtCapitalAmortizacion_TextChanged(object sender, EventArgs e)
    {

    }
    protected void btnSalir_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Default2.aspx");
    }
    protected void ddlGrupoCredito_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodGrupo.Text = ddlGrupoCredito.SelectedValue.ToString();
        cargarProductos();

    }

}