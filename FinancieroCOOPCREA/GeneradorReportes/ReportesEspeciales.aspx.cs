using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using System.Data;
using ClosedXML.Excel;
using System.IO;
using Ionic.Zip;
using System.Xml;
using System.Text;
using System.Xml.Linq;
using CapaMD5;
using CapaDeValidacion;

public partial class ReportesEspeciales : System.Web.UI.Page
{
    string sError, sCodigoMoneda = "1", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    DataTable Tabla = new DataTable();
    private DataTable tab1 = new DataTable();
    const string CODIGO_OPCION = "ReportesEspeciales";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarPeriodoContable();
            CargarSucursales();
            try
            {
                if (Request["Cod"].ToString() == "1")
                {
                    txtCodInicial.Text = Request["NumCuentaI"].ToString();
                    lblNomCuentaInicial.Text = Request["NomCuentaI"].ToString();
                    lblI.Text = Request["Cod"].ToString();
                }
                if (Request["Cod"].ToString() == "2")
                {
                    txtCodFinal.Text = Request["NumCuentaF"].ToString();
                    lblNomCuentaFinal.Text = Request["NomCuentaF"].ToString();
                    lblF.Text = Request["Cod"].ToString();
                }
                if (Request["Cod"].ToString() == "11")
                {
                    txtCodInicial.Text = Request["NumCuentaI"].ToString();
                    lblNomCuentaInicial.Text = Request["NomCuentaI"].ToString();
                    txtCodFinal.Text = Request["NumCuentaF"].ToString();
                    lblNomCuentaFinal.Text = Request["NomCuentaF"].ToString();
                    lblCod.Text = Request["Cod"].ToString();
                }
                if (Request["Cod"].ToString() == "22")
                {
                    txtCodInicial.Text = Request["NumCuentaI"].ToString();
                    lblNomCuentaInicial.Text = Request["NomCuentaI"].ToString();
                    txtCodFinal.Text = Request["NumCuentaF"].ToString();
                    lblNomCuentaFinal.Text = Request["NomCuentaF"].ToString();
                    lblCod.Text = Request["Cod"].ToString();
                }
            }
            catch { }

            ddlCodEstructura_SelectedIndexChanged(null, null);
        }
    }

    void CargarPeriodoContable()
    {
        //objUsario objUser = new objUsario();
        objUsario objUse = (objUsario)Session["usuarios"];

        DataSet dt = (new clsGeneral((objGeneral)Session["servidor"])).CargaP_LISTAR_PERIODOS(objUse.SCodigoEmp, objUse.SCodSuc, out sError);
        ddlPeriodoContable.DataTextField = "per_descripcion";
        ddlPeriodoContable.DataValueField = "per_codigo";
        ddlPeriodoContable.DataSource = dt.Tables[0];
        ddlPeriodoContable.DataBind();
        ddlPeriodoContable_SelectedIndexChanged(null, null);
        ddlPeriodoContable.SelectedIndex = 0;
        lblNomCuentaInicial.Text = "";
        lblNomCuentaFinal.Text = "";
        txtFechaInicial.Text = DateTime.Today.ToString();
        txtFechaFinal.Text = DateTime.Today.ToString();
        txtFechaCorte.Text = DateTime.Today.ToString();

    }

    void CargarSucursales()
    {
        objUsario objUse = (objUsario)Session["usuarios"];

        DataSet dt = (new CapaDeDatos.clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
        ddlSucursal.DataTextField = "descripcion";
        ddlSucursal.DataValueField = "codigo_sucursal";
        ddlSucursal.DataSource = dt.Tables[0];
        ddlSucursal.DataBind();
    }

    void mostrar(Boolean ban)
    {
        pnlMeses.Visible = ban;
        pnlMeses1.Visible = ban;
        pnlFechas.Visible = !ban;
        pnlOpciones.Visible = ban;

    }

    void CodigoInicial()
    {
        try
        {
            lblNomCuentaInicial.Text = null;
            if (txtCodInicial.Text.Length == 0)
            {
                lblNomCuentaInicial.ForeColor = System.Drawing.Color.Red;
                lblNomCuentaInicial.Text = "La Cuenta Inicial esta en Blanco...";
                return;
            }
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsGeneral((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(ddlPeriodoContable.SelectedValue.ToString(), objUse.SCodigoEmp,
                                                                                                            objUse.SCodSuc, sCodigoMoneda, "3",
                                                                                                            txtCodInicial.Text, "", "C", out sError);
            lblNomCuentaInicial.ForeColor = System.Drawing.Color.Green;
            lblNomCuentaInicial.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            txtCodFinal.Focus();
        }
        catch
        {
            lblNomCuentaInicial.ForeColor = System.Drawing.Color.Red;
            lblNomCuentaInicial.Text = "Cuenta No Existe...";
        }
    }

    void CodigoFinal()
    {
        try
        {
            lblNomCuentaFinal.Text = null;
            if (txtCodFinal.Text.Length == 0)
            {
                lblNomCuentaFinal.ForeColor = System.Drawing.Color.Red;
                lblNomCuentaFinal.Text = "La Cuenta Final esta en Blanco...";
                return;
            }
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet dt = (new clsGeneral((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(ddlPeriodoContable.SelectedValue.ToString(), objUse.SCodigoEmp,
                                                                                                            objUse.SCodSuc, sCodigoMoneda, "3",
                                                                                                            txtCodFinal.Text, "", "C", out sError);
            lblNomCuentaFinal.ForeColor = System.Drawing.Color.Green;
            lblNomCuentaFinal.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
        }
        catch
        {
            lblNomCuentaFinal.ForeColor = System.Drawing.Color.Red;
            lblNomCuentaFinal.Text = "Cuenta No Existe...";
        }
    }

    void GenerarReporte()
    {
        if (rblBalanceGeneral.Checked || rblBalanceResultados.Checked)
        {
            string sMeses = "";
            if (chk1.Checked)
                sMeses += "01*";
            if (chk2.Checked)
                sMeses += "02*";
            if (chk3.Checked)
                sMeses += "03*";
            if (chk4.Checked)
                sMeses += "04*";
            if (chk5.Checked)
                sMeses += "05*";
            if (chk6.Checked)
                sMeses += "06*";
            if (chk7.Checked)
                sMeses += "07*";
            if (chk8.Checked)
                sMeses += "08*";
            if (chk9.Checked)
                sMeses += "09*";
            if (chk10.Checked)
                sMeses += "10*";
            if (chk11.Checked)
                sMeses += "11*";
            if (chk12.Checked)
                sMeses += "12*";
            if (chkFechaCorte.Checked)
                //sMeses += "13" + txtFechaCorte.Text.ToString().PadLeft(2, '0') + "/" + txtFechaCorte.Text.ToString().PadLeft(2, '0') + "/" + txtFechaCorte.Text.ToString() + "*";
                sMeses += "13" + txtFechaCorte.Text + "*";

            if (sMeses.Trim().Length > 0)
                sMeses = sMeses.Substring(0, sMeses.Trim().Length - 1);
            else
            {
                OKMessageBox1.ShowMessage("Debe Seleccionar un Mes por lo Menos");
                return;
            }

            string sConsolidado;
            //  = chkConsolidado.Checked ? "0" : "1";

            if (chkConsolidado.Checked)
            {
                sConsolidado = "1";
            }
            else
                sConsolidado = "0";

            string sTipobalance = "";
            string sNivel = "";
            if (rblBalanceGeneral.Checked)
                sTipobalance = "BG";
            if (rblBalanceResultados.Checked)
                sTipobalance = "ER";

            if (lblValor.Text.Length != 0)
            {
                sNivel = lblValor.Text;
            }
            else
            {
                OKMessageBox1.ShowMessage("Seleccione uno de los Niveles...");
                return;
            }
            string sConsideraCierre = chkConsideraCierrePeriodo.Checked ? "1" : "0";
            string sMensual = chkBalanceMensual.Checked ? "1" : "0";
            string sCuentaCero = chkCuentasSaldo0.Checked ? "1" : "0";
            string sGrupoAxuliar = "";
            if (rblAuxiliares.Checked)
                sGrupoAxuliar = "A";
            if (rblGrupos.Checked)
                sGrupoAxuliar = "G";

            objUsario objUse = (objUsario)Session["usuarios"];
            string sMensaje;
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportesEspeciales(objUse.SCodigoEmp, objUse.SCodigoUser, sMeses, ddlPeriodoContable.SelectedValue.ToString(),
                                                                                        sConsolidado, ddlSucursal.SelectedValue.ToString(), sTipobalance, sNivel, sConsideraCierre, txtCodInicial.Text, txtCodFinal.Text, sMensual,
                                                                                        sCuentaCero, sGrupoAxuliar, out sMensaje, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sMensaje.Trim().Length > 0)
                {
                    Session["Tabla"] = dt;
                    grdResultado.DataSource = dt.Tables[0];
                    grdResultado.DataBind();

                    if (grdResultado.Rows.Count != 0)
                    {
                        btnExcel.Enabled = true;
                        btnXML.Enabled = true;
                        btnTXT.Enabled = true;
                        txtSeparador.Enabled = true;

                        pnlGrilla.Visible = true;
                        pnlReportesEspeciales.Visible = false;
                    }
                    else
                    {
                        btnExcel.Enabled = false;
                        btnXML.Enabled = false;
                        btnTXT.Enabled = false;
                        txtSeparador.Enabled = false;

                        pnlGrilla.Visible = true;
                        pnlReportesEspeciales.Visible = false;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR REPORTES ESPECIALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR REPORTES ESPECIALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }


        if (rblBalanceComprobacion.Checked)
        {
            string sNivel = "";
            if (lblValor.Text.Length != 0)
            {
                sNivel = lblValor.Text;
            }
            else
            {
                OKMessageBox1.ShowMessage("Seleccione uno de los Niveles...");
            }
            objUsario objUse = (objUsario)Session["usuarios"];
            string sConsolidado = chkConsolidado.Checked ? "0" : "1";
            string sMensaje;
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportesEspecialesCompro(objUse.SCodigoEmp, objUse.SCodigoUser, ddlPeriodoContable.SelectedValue.ToString(),
                                                                                        sConsolidado, ddlSucursal.SelectedValue.ToString(), sNivel, txtCodInicial.Text, txtCodFinal.Text,
                                                                                        txtFechaInicial.Text, txtFechaFinal.Text.ToString(),
                                                                                        out sMensaje, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sMensaje.Trim().Length > 0)
                {
                    Tabla = dt.Tables[0];
                    grdResultado.DataSource = dt.Tables[0];
                    grdResultado.DataBind();

                    if (grdResultado.Rows.Count != 0)
                    {
                        btnExcel.Enabled = true;
                        btnXML.Enabled = true;
                        btnTXT.Enabled = true;
                        txtSeparador.Enabled = true;

                        pnlGrilla.Visible = true;
                        pnlReportesEspeciales.Visible = false;
                    }
                    else
                    {
                        btnExcel.Enabled = false;
                        btnXML.Enabled = false;
                        btnTXT.Enabled = false;
                        txtSeparador.Enabled = false;

                        pnlGrilla.Visible = true;
                        pnlReportesEspeciales.Visible = false;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS REPORTES ESPECIALES COMPRO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS REPORTES ESPECIALES COMPRO");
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

    DataTable GetDataTable(GridView dtg)
    {
        DataTable dt = new DataTable();
        if (dtg.HeaderRow != null)
        {
            for (int i = 0; i < dtg.HeaderRow.Cells.Count; i++)
            {
                dt.Columns.Add(dtg.HeaderRow.Cells[i].Text);
            }
        }
        foreach (GridViewRow row in dtg.Rows)
        {
            DataRow dr;
            dr = dt.NewRow();

            for (int i = 0; i < row.Cells.Count; i++)
            {
                dr[i] = row.Cells[i].Text;//.Replace(" ", "")
            }
            dt.Rows.Add(dr);
        }

        return dt;
    }

    void Excel()
    {
        try
        {
            //if (grdResultado.Rows.Count <= 0)
            //    return;

            DataSet dt = new DataSet();

            if (rblBalanceGeneral.Checked || rblBalanceResultados.Checked)
            {
                string sMeses = "";
                if (chk1.Checked)
                    sMeses += "01*";
                if (chk2.Checked)
                    sMeses += "02*";
                if (chk3.Checked)
                    sMeses += "03*";
                if (chk4.Checked)
                    sMeses += "04*";
                if (chk5.Checked)
                    sMeses += "05*";
                if (chk6.Checked)
                    sMeses += "06*";
                if (chk7.Checked)
                    sMeses += "07*";
                if (chk8.Checked)
                    sMeses += "08*";
                if (chk9.Checked)
                    sMeses += "09*";
                if (chk10.Checked)
                    sMeses += "10*";
                if (chk11.Checked)
                    sMeses += "11*";
                if (chk12.Checked)
                    sMeses += "12*";
                if (chkFechaCorte.Checked)
                    //sMeses += "13" + txtFechaCorte.Text.ToString().PadLeft(2, '0') + "/" + txtFechaCorte.Text.ToString().PadLeft(2, '0') + "/" + txtFechaCorte.Text.ToString() + "*";
                    sMeses += "13" + txtFechaCorte.Text + "*";

                if (sMeses.Trim().Length > 0)
                    sMeses = sMeses.Substring(0, sMeses.Trim().Length - 1);
                else
                {
                    OKMessageBox1.ShowMessage("Debe Seleccionar un Mes por lo Menos");
                    return;
                }

                string sConsolidado;
                //  = chkConsolidado.Checked ? "0" : "1";

                if (chkConsolidado.Checked)
                {
                    sConsolidado = "1";
                }
                else
                    sConsolidado = "0";

                string sTipobalance = "";
                string sNivel = "";
                if (rblBalanceGeneral.Checked)
                    sTipobalance = "BG";
                if (rblBalanceResultados.Checked)
                    sTipobalance = "ER";

                if (lblValor.Text.Length != 0)
                {
                    sNivel = lblValor.Text;
                }
                else
                {
                    OKMessageBox1.ShowMessage("Seleccione uno de los Niveles...");
                    return;
                }
                string sConsideraCierre = chkConsideraCierrePeriodo.Checked ? "1" : "0";
                string sMensual = chkBalanceMensual.Checked ? "1" : "0";
                string sCuentaCero = chkCuentasSaldo0.Checked ? "1" : "0";
                string sGrupoAxuliar = "";
                if (rblAuxiliares.Checked)
                    sGrupoAxuliar = "A";
                if (rblGrupos.Checked)
                    sGrupoAxuliar = "G";

                objUsario objUse = (objUsario)Session["usuarios"];
                string sMensaje;
                dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportesEspeciales(objUse.SCodigoEmp, objUse.SCodigoUser, sMeses, ddlPeriodoContable.SelectedValue.ToString(),
                                                                                            sConsolidado, ddlSucursal.SelectedValue.ToString(), sTipobalance, sNivel, sConsideraCierre, txtCodInicial.Text, txtCodFinal.Text, sMensual,
                                                                                            sCuentaCero, sGrupoAxuliar, out sMensaje, out sError);
                if (sError.Trim().Length == 0)
                {
                    if (sMensaje.Trim().Length > 0)
                    {
                        if (dt.Tables.Count != null && dt.Tables.Count != 0)
                        {
                            if (dt.Tables[0].Rows.Count == 0)
                            {
                                OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...");
                                return;
                            }
                        }
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                    return;
                }

            }


            if (rblBalanceComprobacion.Checked)
            {
                string sNivel = "";
                if (lblValor.Text.Length != 0)
                {
                    sNivel = lblValor.Text;
                }
                else
                {
                    OKMessageBox1.ShowMessage("Seleccione uno de los Niveles...");
                }
                objUsario objUse = (objUsario)Session["usuarios"];
                string sConsolidado = chkConsolidado.Checked ? "0" : "1";
                string sMensaje;
                dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportesEspecialesCompro(objUse.SCodigoEmp, objUse.SCodigoUser, ddlPeriodoContable.SelectedValue.ToString(),
                                                                                            sConsolidado, ddlSucursal.SelectedValue.ToString(), sNivel, txtCodInicial.Text, txtCodFinal.Text,
                                                                                            txtFechaInicial.Text, txtFechaFinal.Text.ToString(),
                                                                                            out sMensaje, out sError);
                if (sError.Trim().Length == 0)
                {
                    if (sMensaje.Trim().Length > 0)
                    {
                        if (dt.Tables.Count != null && dt.Tables.Count != 0)
                        {
                            if (dt.Tables[0].Rows.Count == 0)
                            {
                                OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...");
                                return;
                            }
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR REPORTES ESPECIALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR REPORTES ESPECIALES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            //string ruta = @"C:\ReportesEspeciales";
            //Directory.CreateDirectory(ruta);

            //var wb = new XLWorkbook();

            //dt = GetDataTable(grdResultado);

            string ruta = @"C:\ReportesEspeciales";
            Directory.CreateDirectory(ruta);

            //string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            //Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dt.Tables[0]);
            //a1 = subruta + "\\Cabecera.xlsx";
            wbCabecera.SaveAs(@"" + ruta + "\\Reporte.xlsx");



            //wb.Worksheets.Add(dt, "DATOS");
            //wb.SaveAs(@"" + ruta + "\\Reporte.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Reporte.xlsx");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR REPORTES ESPECIALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR REPORTES ESPECIALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void XML()
    {
        try
        {
            DataTable dt = new DataTable();

            dt = GetDataTable(grdResultado);
            dt.TableName = "DATOS";
            string ruta = @"C:\ReportesEspeciales";
            Directory.CreateDirectory(ruta);

            dt.WriteXml(@"" + ruta + "\\Reporte.XML");

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Reporte.xml");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }


    void Texto()
    {
        try
        {
            if (txtSeparador.Text.Trim().Length > 0)
            {
                DataTable dt = new DataTable();
                dt = GetDataTable(grdResultado);

                string ruta = @"C:\ReportesEspeciales";
                Directory.CreateDirectory(ruta);

                StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\Reporte.txt");
                foreach (DataRow dr in dt.Rows)
                {
                    string sLinea = "", linea = "";
                    foreach (DataColumn dc in dt.Columns)
                    {
                        sLinea += dr[dc].ToString() + txtSeparador.Text;
                    }
                    linea = sLinea.Substring(0, sLinea.Length - txtSeparador.Text.Length);
                    objWrite.WriteLine(linea);
                }
                objWrite.Close();

                Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Reporte.txt");
            }
            else
                OKMessageBox1.ShowMessage("Debe Tener Un Separador por lo Menos");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TEXTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TEXTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void Buscar()
    {
        try
        {
            if (rbMovimiento.Checked)
                lblOpciones.Text = "M";

            if (rbGrupo.Checked)
                lblOpciones.Text = "G";

            if (rbTodo.Checked)
                lblOpciones.Text = "T";

            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsGeneral((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(lblPeriodo.Text, objUse.SCodigoEmp,
                                                                                                          objUse.SCodSuc, sCodigoMoneda, "3", txtNumCuenta.Text, txtNomCuenta.Text,
                                                                                                           lblOpciones.Text, out sError);
            if (sError.Length == 0)
            {
                grdPlanCuentas.DataSource = dt.Tables[0];
                grdPlanCuentas.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PLAN CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PLAN CUENTAS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PLAN CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PLAN CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void GenXML()
    {
        string sPv_Error;
        string a1, a2, a3, a4;

        lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
        lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
        lblAnio.Text = txtFechaFinal.Text.Substring(6);

        try
        {
            string sNivel = "";
            if (lblValor.Text.Length != 0)
            {
                sNivel = lblValor.Text;
            }
            else
            {
                OKMessageBox1.ShowMessage("Seleccione uno de los Niveles...");
            }
            objUsario objUse = (objUsario)Session["usuarios"];
            string sConsolidado = chkConsolidado.Checked ? "0" : "1";
            string CodSucursal;

            if (chkConsolidado.Checked == true)
            {
                CodSucursal = "";
            }
            else
            {
                CodSucursal = ddlSucursal.SelectedValue;
            }
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).ReporteLiquidez(txtCodInicial.Text, txtCodFinal.Text, txtFechaInicial.
                                                                             Text, txtFechaFinal.Text, lblValor.Text, ddlPeriodoContable.SelectedValue,
                                                                             objUse.SCodigoEmp, CodSucursal, objUse.SCodigoUser, objUse.SNombreMaquina,
                                                                             out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    string RUC;
                    try
                    {
                        DataSet dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM temp_codigo_institucion_seps ", out sError));
                        if (sError.Length == 0)
                        {
                            RUC = dt1.Tables[0].Rows[0][0].ToString();
                        }
                        else
                        {

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN");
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }




                    DataSet dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_REP_BALANCE_LIQUIDEZ ORDER BY CUE_CODIGO", out sError));

                    if (sError.Length == 0)
                    {
                        string ruta, rutaPrin, rutazip, md5;

                        ZipFile zip = new ZipFile();

                        rutaPrin = @"C:\ReportesLiquidez";
                        Directory.CreateDirectory(rutaPrin);

                        ruta = @"" + rutaPrin + "\\" + ddlCodEstructura.SelectedValue + "_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
                        Directory.CreateDirectory(ruta);

                        rutazip = ruta + "\\" + ddlCodEstructura.SelectedValue + "_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
                        md5 = @"" + ruta + "\\" + ddlCodEstructura.SelectedValue + "_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
                        FileStream myFileStream = new FileStream(ruta + "\\" + ddlCodEstructura.SelectedValue + "_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
                        XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

                        writerxml.WriteStartDocument();

                        XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
                        XElement cabecera = new XElement("fondo",
                                            new XAttribute("estructura", ddlCodEstructura.SelectedValue),
                                            new XAttribute("rucEntidad", RUC),
                                            new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                            new XAttribute("numRegistro", dt2.Tables[0].Rows.Count),
                                            new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                            new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/fondos fondos/fondo.xsd"),
                                            new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/fondos"));

                        for (int i = 0; i < dt2.Tables[0].Rows.Count; i++)
                        {
                            XElement elemento = new XElement("elemento",
                                                new XAttribute("codigoContable", dt2.Tables[0].Rows[i]["CUE_CODIGO"].ToString()),
                                                new XAttribute("saldoCuenta", dt2.Tables[0].Rows[i]["SALDO"].ToString()));
                            cabecera.Add(elemento);
                        }

                        cabecera.WriteTo(writerxml);
                        writerxml.Close();

                        clsMD5 Codigo = new clsMD5();
                        string cod_hash = Codigo.CalculateFileHash(rutazip, clsMD5.Algorithm.MD5);

                        FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
                        StreamWriter writer1 = new StreamWriter(outstream);
                        writer1.WriteLine(cod_hash);
                        writer1.Close();

                        zip.AddFile(rutazip, "");
                        zip.AddFile(md5, "");
                        zip.Save(ruta + ".zip");

                        if (Directory.Exists(ruta))
                        {
                            Directory.Delete(ruta, true);
                        }
                        Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS LIQUIDEZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS LIQUIDEZ");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE LIQUIDEZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE LIQUIDEZ");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REPORTE LIQUIDEZ", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : REPORTE LIQUIDEZ");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void GenReporteExcel()
    {
        string sPv_Error;
        string a1, a2, a3, a4;
        try
        {
            string sNivel = "";
            if (lblValor.Text.Length != 0)
            {
                sNivel = lblValor.Text;
            }
            else
            {
                OKMessageBox1.ShowMessage("Seleccione uno de los Niveles...");
            }
            objUsario objUse = (objUsario)Session["usuarios"];
            string sConsolidado = chkConsolidado.Checked ? "0" : "1";
            string CodSucursal;
            if (chkConsolidado.Checked == true)
            {
                CodSucursal = "";
            }
            else
            {
                CodSucursal = ddlSucursal.SelectedValue;
            }


            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).ReporteLiquidez(txtCodInicial.Text, txtCodFinal.Text, txtFechaInicial.
                                                                             Text, txtFechaFinal.Text, lblValor.Text, ddlPeriodoContable.SelectedValue,
                                                                             objUse.SCodigoEmp, CodSucursal, objUse.SCodigoUser, objUse.SNombreMaquina,
                                                                             out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {

                    DataSet dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_REP_BALANCE_LIQUIDEZ ORDER BY CUE_CODIGO", out sError));

                    if (sError.Length == 0)
                    {
                        string rutaPrin = @"C:\ReportesLiquidez";
                        Directory.CreateDirectory(rutaPrin);

                        string subruta = @"" + rutaPrin + "\\ArchivosExcel";
                        Directory.CreateDirectory(subruta);

                        var wbCli = new XLWorkbook();
                        wbCli.Worksheets.Add(dt1.Tables[0]);
                        a1 = subruta + "\\ReporteLiquidez.xlsx";
                        wbCli.SaveAs(subruta + "\\ReporteLiquidez.xlsx");

                        Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\" + "ReporteLiquidez.xlsx");
                        //Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");  
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS LIQUIDEZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS LIQUIDEZ");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE LIQUIDEZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE LIQUIDEZ");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REPORTE LIQUIDEZ", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : REPORTE LIQUIDEZ");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    protected void ddlPeriodoContable_SelectedIndexChanged(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        DataSet dt1 = (new clsGeneral((objGeneral)Session["servidor"])).CargarDatosNiveles("PLA3", ddlPeriodoContable.SelectedValue.ToString(), objUse.SCodigoEmp,
                                                                                                       objUse.SCodSuc, out sError);
        grdNiveles.DataSource = dt1.Tables[0];
        grdNiveles.DataBind();
    }

    protected void rblBalanceGeneral_CheckedChanged(object sender, EventArgs e)
    {
        btnGenerarRep.Visible = true;
        btnExcel.Visible = true;
        btnGenXML.Visible = false;
        btnGenExcel.Visible = false;
        rblBalanceComprobacion.Checked = false;
        rblBalanceResultados.Checked = false;
        rbBalanceLiquidez.Checked = false;

        txtCodEstructura.Visible = false;
        ddlCodEstructura.Visible = false;
        lblEtiEstruc.Visible = false;

        mostrar(true);
    }
    protected void rblBalanceComprobacion_CheckedChanged(object sender, EventArgs e)
    {
        if (rblBalanceComprobacion.Checked)
        {
            btnGenerarRep.Visible = true;
            btnExcel.Visible = true;
            btnGenXML.Visible = false;
            btnGenExcel.Visible = false;
            rblBalanceGeneral.Checked = false;
            rblBalanceResultados.Checked = false;
            rbBalanceLiquidez.Checked = false;

            txtCodEstructura.Visible = false;
            ddlCodEstructura.Visible = false;
            lblEtiEstruc.Visible = false;

            mostrar(false);
        }
    }
    protected void rblBalanceResultados_CheckedChanged(object sender, EventArgs e)
    {
        if (rblBalanceResultados.Checked)
        {
            btnGenerarRep.Visible = true;
            btnExcel.Visible = true;
            btnGenXML.Visible = false;
            btnGenExcel.Visible = false;
            rblBalanceGeneral.Checked = false;
            rblBalanceComprobacion.Checked = false;
            rbBalanceLiquidez.Checked = false;

            txtCodEstructura.Visible = false;
            ddlCodEstructura.Visible = false;
            lblEtiEstruc.Visible = false;

            mostrar(true);
        }
    }

    protected void rblGrupos_CheckedChanged(object sender, EventArgs e)
    {
        if (rblGrupos.Checked)
        {
            rblAuxiliares.Checked = false;
        }
    }
    protected void rblAuxiliares_CheckedChanged(object sender, EventArgs e)
    {
        if (rblAuxiliares.Checked)
        {
            rblGrupos.Checked = false;
        }
    }
    protected void txtCodInicial_TextChanged(object sender, EventArgs e)
    {
        CodigoInicial();
    }
    protected void txtCodFinal_TextChanged(object sender, EventArgs e)
    {
        CodigoFinal();
    }

    protected void btnCodFinal_Click(object sender, EventArgs e)
    {
        lblI.Text = "2";

        lblNomCuentaI.Text = null;
        lblNomCuentaF.Text = null;
        lblNumCuentaI.Text = null;
        lblNumCuentaF.Text = null;

        lblPeriodo.Text = ddlPeriodoContable.SelectedValue;
        pnlReportesEspeciales.Visible = false;
        pnlPlanCuentas.Visible = true;

        /*
        if (lblI.Text == "1")
        {
            lblCod.Text = "22";
            Response.Redirect("~/PlanCuentasPopup.aspx?Periodo=" + ddlPeriodoContable.SelectedValue.ToString() + "&CuentaF=" + txtCodFinal.Text + "&NombreF=" + lblNomCuentaFinal.Text + "&CuentaI=" + txtCodInicial.Text + "&NombreI=" + lblNomCuentaInicial.Text + "&Cod=" + lblCod.Text);
        }
        else
        {
            if (lblCod.Text == "11")
            {
                lblCod.Text = "22";
                Response.Redirect("~/PlanCuentasPopup.aspx?Periodo=" + ddlPeriodoContable.SelectedValue.ToString() + "&CuentaF=" + txtCodFinal.Text + "&NombreF=" + lblNomCuentaFinal.Text + "&CuentaI=" + txtCodInicial.Text + "&NombreI=" + lblNomCuentaInicial.Text + "&Cod=" + lblCod.Text);
            }
            else
            {
                if (lblCod.Text == "22")
                {
                    lblCod.Text = "22";
                    Response.Redirect("~/PlanCuentasPopup.aspx?Periodo=" + ddlPeriodoContable.SelectedValue.ToString() + "&CuentaF=" + txtCodFinal.Text + "&NombreF=" + lblNomCuentaFinal.Text + "&CuentaI=" + txtCodInicial.Text + "&NombreI=" + lblNomCuentaInicial.Text + "&Cod=" + lblCod.Text);
                }
                else
                {
                    lblF.Text = "2";
                    Response.Redirect("~/PlanCuentasPopup.aspx?Periodo=" + ddlPeriodoContable.SelectedValue.ToString() + "&CuentaF=" + txtCodFinal.Text + "&NombreF=" + lblNomCuentaFinal.Text + "&Cod=" + lblF.Text);
                }
            }
        }
        */
    }
    protected void btnGenerarRep_Click(object sender, EventArgs e)
    {
        GenerarReporte();

    }
    protected void btnCodInicial_Click(object sender, EventArgs e)
    {
        lblI.Text = "1";

        lblNomCuentaI.Text = null;
        lblNomCuentaF.Text = null;
        lblNumCuentaI.Text = null;
        lblNumCuentaF.Text = null;

        lblPeriodo.Text = ddlPeriodoContable.SelectedValue;
        pnlReportesEspeciales.Visible = false;
        pnlPlanCuentas.Visible = true;

        /*
        if (lblF.Text == "2")
        {
            lblCod.Text = "11";
            Response.Redirect("~/PlanCuentasPopup.aspx?Periodo=" + ddlPeriodoContable.SelectedValue.ToString() + "&CuentaF=" + txtCodFinal.Text + "&NombreF=" + lblNomCuentaFinal.Text + "&CuentaI=" + txtCodInicial.Text + "&NombreI=" + lblNomCuentaInicial.Text + "&Cod=" + lblCod.Text);
        }
        else
        {
            if (lblCod.Text == "22")
            {
                lblCod.Text = "11";
                Response.Redirect("~/PlanCuentasPopup.aspx?Periodo=" + ddlPeriodoContable.SelectedValue.ToString() + "&CuentaF=" + txtCodFinal.Text + "&NombreF=" + lblNomCuentaFinal.Text + "&CuentaI=" + txtCodInicial.Text + "&NombreI=" + lblNomCuentaInicial.Text + "&Cod=" + lblCod.Text);
            }
            else
            {
                if (lblCod.Text == "11")
                {
                    lblCod.Text = "11";
                    Response.Redirect("~/PlanCuentasPopup.aspx?Periodo=" + ddlPeriodoContable.SelectedValue.ToString() + "&CuentaF=" + txtCodFinal.Text + "&NombreF=" + lblNomCuentaFinal.Text + "&CuentaI=" + txtCodInicial.Text + "&NombreI=" + lblNomCuentaInicial.Text + "&Cod=" + lblCod.Text);
                }
                else
                {
                    lblI.Text = "1";
                    Response.Redirect("~/PlanCuentasPopup.aspx?Periodo=" + ddlPeriodoContable.SelectedValue.ToString() + "&CuentaI=" + txtCodInicial.Text + "&NombreI=" + lblNomCuentaInicial.Text + "&Cod=" + lblI.Text);
                }
                
            }
        }
        */
    }
    protected void grdNiveles_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblValor.Text = ((Label)grdNiveles.SelectedRow.FindControl("lblParValorGRD")).Text;
    }
    protected void btnSalir_Click(object sender, EventArgs e)
    {
        pnlGrilla.Visible = false;
        pnlReportesEspeciales.Visible = true;
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        Excel();
    }
    protected void btnXML_Click(object sender, EventArgs e)
    {
        XML();
    }
    protected void btnTXT_Click(object sender, EventArgs e)
    {
        Texto();
    }
    protected void grdPlanCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblNomCuentaI.Text = null;
        lblNomCuentaF.Text = null;
        lblNumCuentaI.Text = null;
        lblNumCuentaF.Text = null;

        if (lblI.Text == "1")
        {
            lblNumCuentaI.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCodCuenta")).Text;
            lblNomCuentaI.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCuenDes")).Text;
        }
        if (lblI.Text == "2")
        {
            lblNumCuentaF.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCodCuenta")).Text;
            lblNomCuentaF.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCuenDes")).Text;
        }
    }
    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        pnlReportesEspeciales.Visible = true;
        pnlPlanCuentas.Visible = false;

        if (lblI.Text == "1")
        {
            txtCodInicial.Text = lblNumCuentaI.Text;
            lblNomCuentaInicial.Text = lblNomCuentaI.Text;
        }
        if (lblI.Text == "2")
        {
            txtCodFinal.Text = lblNumCuentaF.Text;
            lblNomCuentaFinal.Text = lblNomCuentaF.Text;
        }
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Buscar();
    }
    protected void btnSalirPlanCuentas_Click(object sender, EventArgs e)
    {
        pnlReportesEspeciales.Visible = true;
        pnlPlanCuentas.Visible = false;
    }
    protected void rbMovimiento_CheckedChanged(object sender, EventArgs e)
    {
        rbGrupo.Checked = false;
        rbTodo.Checked = false;
    }
    protected void rbGrupo_CheckedChanged(object sender, EventArgs e)
    {
        rbMovimiento.Checked = false;
        rbTodo.Checked = false;
    }
    protected void rbTodo_CheckedChanged(object sender, EventArgs e)
    {
        rbMovimiento.Checked = false;
        rbGrupo.Checked = false;
    }
    protected void btnGenXML_Click(object sender, EventArgs e)
    {
        if (txtCodFinal.Text.Length != 0 && txtCodInicial.Text.Length != 0)
        {
            if (ddlPeriodoContable.SelectedValue.Length != 0)
            {
                if (lblValor.Text.Length != 0)
                {
                    GenXML();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar Uno de los Niveles...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Selecionar el Periodo");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Código Inicial y Codigo Final...");
        }
    }
    protected void btnGenExcel_Click(object sender, EventArgs e)
    {
        if (txtCodFinal.Text.Length != 0 && txtCodInicial.Text.Length != 0)
        {
            if (ddlPeriodoContable.SelectedValue.Length != 0)
            {
                if (lblValor.Text.Length != 0)
                {
                    GenReporteExcel();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar Uno de los Niveles...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Selecionar el Periodo");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Código Inicial y Codigo Final...");
        }
    }
    protected void rbBalanceLiquidez_CheckedChanged(object sender, EventArgs e)
    {
        if (rbBalanceLiquidez.Checked == true)
        {
            btnGenXML.Visible = true;
            btnGenExcel.Visible = true;

            btnGenerarRep.Visible = false;
            btnExcel.Visible = false;

            rblBalanceGeneral.Checked = false;
            rblBalanceResultados.Checked = false;
            rblBalanceComprobacion.Checked = false;

            txtCodEstructura.Visible = true;
            ddlCodEstructura.Visible = true;
            lblEtiEstruc.Visible = true;

            mostrar(false);
        }
    }
    protected void ddlCodEstructura_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodEstructura.Text = ddlCodEstructura.SelectedValue;
    }
}