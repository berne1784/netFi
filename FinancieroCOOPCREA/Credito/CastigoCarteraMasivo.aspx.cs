using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.IO;
using ClosedXML.Excel;
using CapaDeDatosCaja;
using CapaDeValidacion;

public partial class Credito_CastigoCarteraMasivo : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_CARTERA_MASIVA";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            ListaCartera(out sMensajeError, out sEtiqueta);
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

    private void ListaCartera(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaCarteraMasivo(out sError);
            if (sError.Length == 0)
            {
                grdCastigoCartera.DataSource = ds.Tables[0];
                grdCastigoCartera.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA BIENES DEVOLUCION";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA BIENES DEVOLUCION";
            sMensajeError = "" + ex;
        }
    }

    private void GenerarExcel()
    {
        try
        {
            DataSet dtA = new DataSet();

            DataTable dt = new DataTable("EXCEL");

            dt.Columns.Add("CODIGO_SUCURSAL");
            dt.Columns.Add("IDENTIFICACION");
            dt.Columns.Add("CODIGO_SOCIO");
            dt.Columns.Add("NOMBRE");
            dt.Columns.Add("SALDO_CAPITAL");
            dt.Columns.Add("VALOR_REAL");
            dt.Columns.Add("NUMERO_CREDITO");
            dt.Columns.Add("DIAS_ATRASO");
            dt.Columns.Add("USUARIO");
            dt.Columns.Add("OFICIAL");

            for (int i = 0; i < grdCastigoCartera.Rows.Count; i++)
            {
                if (((CheckBox)grdCastigoCartera.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["CODIGO_SUCURSAL"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblCodigoSucursalGRDCASCAR")).Text;
                    dw["IDENTIFICACION"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblNumeroIDGRDCASCAR")).Text;
                    dw["CODIGO_SOCIO"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblCodigoSocioGRDCASCAR")).Text;
                    dw["NOMBRE"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblNombreSocioGRDCASCAR")).Text;
                    dw["SALDO_CAPITAL"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblSaldoCapitalGRDCASCAR")).Text;
                    dw["VALOR_REAL"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblValorCapitalGRDCASCAR")).Text;
                    dw["NUMERO_CREDITO"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblNumeroOperacionGRDCASCAR")).Text;
                    dw["DIAS_ATRASO"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblDiasAtrasoGRDCASCAR")).Text;
                    dw["USUARIO"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblUsuarioGRDCASCAR")).Text;
                    dw["OFICIAL"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblOficialGRDCASCAR")).Text;

                    dt.Rows.Add(dw);
                }
            }

            dtA.Tables.Add(dt);

            string ruta = @"C:\tempCastigoCarteramasiva";
            string subruta = @"" + ruta + "\\Cartera";
            string sFile = "";
            Directory.CreateDirectory(subruta);

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook(XLEventTracking.Disabled);
            var worksheet = workbook.Worksheets.Add("CASTIGO_CARTERA");

            int aux1 = 1, aux2 = 0;

            worksheet.Cell("A" + aux1).SetValue("CASTIGO DE CARTERA").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            aux1++;

            worksheet.Cell("A" + aux1).InsertTable(dtA.Tables[0].AsEnumerable());
            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(@"" + ruta + "\\Cartera.xlsx");
            sFile = @"" + ruta + "\\Cartera.xlsx";
            
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Cartera.xlsx", false);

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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelec_CheckedChanged(object sender, EventArgs e)
    {
        decimal dTotalSaldoCapital = 0;

        try
        {
            for (int i = 0; i < grdCastigoCartera.Rows.Count; i++)
            {
                if (((CheckBox)grdCastigoCartera.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    grdCastigoCartera.Rows[i].BackColor = System.Drawing.Color.Yellow;
                    dTotalSaldoCapital = dTotalSaldoCapital + Convert.ToDecimal(((Label)grdCastigoCartera.Rows[i].FindControl("lblSaldoCapitalGRDCASCAR")).Text);
                }
                else
                    grdCastigoCartera.Rows[i].BackColor = System.Drawing.Color.White;
            }

            lblTotalSaldoCapital.Text = Convert.ToDecimal(dTotalSaldoCapital).ToString("#####0.00");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable("DATOS");

            dt.Columns.Add("CODIGO_SUCURSAL");
            dt.Columns.Add("IDENTIFICACION");
            dt.Columns.Add("CODIGO_SOCIO");
            dt.Columns.Add("NOMBRE");
            dt.Columns.Add("VALOR_REAL");
            dt.Columns.Add("NUMERO_CREDITO");
            dt.Columns.Add("USUARIO");
            dt.Columns.Add("OFICIAL");

            for (int i = 0; i < grdCastigoCartera.Rows.Count; i++)
            {
                if (((CheckBox)grdCastigoCartera.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["CODIGO_SOCIO"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblCodigoSocioGRDCASCAR")).Text;
                    dw["VALOR_REAL"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblValorCapitalGRDCASCAR")).Text;
                    dw["NUMERO_CREDITO"] = ((Label)grdCastigoCartera.Rows[i].FindControl("lblNumeroOperacionGRDCASCAR")).Text;
                    dw["USUARIO"] = ((objUsario)Session["usuarios"]).SCodigoUser;

                    dt.Rows.Add(dw);
                }
            }

            if ((new clsCaja((objGeneral)Session["servidor"])).GuardarCarteraCastigada(((objUsario)Session["usuarios"]).SCodigoEmp, dt, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se ha guardado exitosamente..");
                    ListaCartera(out sMensajeError, out sEtiqueta);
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
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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

         

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGenerarExcel_Click(object sender, EventArgs e)
    {
        GenerarExcel();
    }

    private void ToalSaldoCapital()
    {

    }

    protected void chkSeleccionarTodos_CheckedChanged(object sender, EventArgs e)
    {
        decimal dTotalSaldoCapital = 0;
        try
        {
            if (chkSeleccionarTodos.Checked == true)
            {
                for (int i = 0; i < grdCastigoCartera.Rows.Count; i++)
                {
                    ((CheckBox)grdCastigoCartera.Rows[i].FindControl("chkSelec")).Checked = true;
                    grdCastigoCartera.Rows[i].BackColor = System.Drawing.Color.Yellow;
                    dTotalSaldoCapital = dTotalSaldoCapital + Convert.ToDecimal(((Label)grdCastigoCartera.Rows[i].FindControl("lblSaldoCapitalGRDCASCAR")).Text);
                }
            }
            else
            {
                for (int i = 0; i < grdCastigoCartera.Rows.Count; i++)
                {
                    grdCastigoCartera.Rows[i].BackColor = System.Drawing.Color.White;
                    ((CheckBox)grdCastigoCartera.Rows[i].FindControl("chkSelec")).Checked = false;
                }
            }

            lblTotalSaldoCapital.Text = Convert.ToDecimal(dTotalSaldoCapital).ToString("#####0.00");
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TODOS LOS REGISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TODOS LOS REGISTROS");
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