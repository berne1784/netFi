using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TarjetasCredito_PopupPlanCuentasFlujoCaja : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupPlanCuentasFlujoCaja";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_PLAN_CTAS_ING_EGR(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    DataTable dtIngre = null;

                    dtIngre = CrearTablaTemporalIngresosEgresos();

                    for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                    {
                        if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() != "4.02")
                        {
                            dtIngre.Rows.Add(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(),
                                             dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(),
                                             dt.Tables[0].Rows[i]["valor"].ToString(),
                                             dt.Tables[0].Rows[i]["OBSERVACIONES"].ToString(),
                                             dt.Tables[0].Rows[i]["TIPO"].ToString());
                        }
                    }

                    grdCuentas.DataSource = dtIngre;
                    grdCuentas.DataBind();

                    DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
                    if (dtCtas == null || dtCtas.Tables["dtIngresosTC"] == null || dtCtas.Tables["dtEgresosTC"] == null)
                        return;
                    for (int i = 0; i < grdCuentas.Rows.Count; i++)
                    {
                        string sNumCta = ((TextBox)grdCuentas.Rows[i].Cells[0].FindControl("txtCodCta")).Text;
                        for (int j = 0; j < dtCtas.Tables["dtIngresosTC"].Rows.Count; j++)
                        {
                            if (dtCtas.Tables["dtIngresosTC"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text = dtCtas.Tables["dtIngresosTC"].Rows[j]["valor"].ToString();
                                ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text = dtCtas.Tables["dtIngresosTC"].Rows[j]["observacion"].ToString();
                            }
                        }
                        for (int j = 0; j < dtCtas.Tables["dtEgresosTC"].Rows.Count; j++)
                        {
                            if (dtCtas.Tables["dtEgresosTC"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text = dtCtas.Tables["dtEgresosTC"].Rows[j]["valor"].ToString();
                                ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text = dtCtas.Tables["dtEgresosTC"].Rows[j]["observacion"].ToString();
                            }
                        }
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS INGRESOS EGRESOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS INGRESOS EGRESOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS INGRESOS EGRESOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS INGRESOS EGRESOS");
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

    DataTable CrearTablaTemporalIngresosEgresos()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("codigo_cuenta", typeof(string)));
        dt.Columns.Add(new DataColumn("descripcion", typeof(string)));
        dt.Columns.Add(new DataColumn("valor", typeof(string)));
        dt.Columns.Add(new DataColumn("observaciones", typeof(string)));
        dt.Columns.Add(new DataColumn("tipo", typeof(string)));
        return dt;
    }
    protected void cmdCargar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
            for (int i = 0; i < grdCuentas.Rows.Count; i++)
            {
                string sNumCta = ((TextBox)grdCuentas.Rows[i].Cells[0].FindControl("txtCodCta")).Text;
                string sDes = ((TextBox)grdCuentas.Rows[i].Cells[1].FindControl("txtDescripcion")).Text;
                string sValor = ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text;
                string sObser = ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text;
                string sTipo = ((TextBox)grdCuentas.Rows[i].Cells[4].FindControl("txtTipo")).Text;
                if (Convert.ToDecimal(sValor) > 0)
                    if (sTipo.Equals("I"))
                    {
                        int k = 0;
                        Boolean ban = false;
                        for (int j = 0; j < dtCtas.Tables["dtIngresosTC"].Rows.Count; j++)
                            if (dtCtas.Tables["dtIngresosTC"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ban = true;
                                k = j;
                                break;
                            }
                        if (!ban)
                            dtCtas.Tables["dtIngresosTC"].Rows.Add(sNumCta, sDes, sValor, sObser);
                        else
                        {
                            dtCtas.Tables["dtIngresosTC"].Rows[k]["valor"] = sValor;
                            dtCtas.Tables["dtIngresosTC"].Rows[k]["observacion"] = sObser;
                        }
                    }
                    else
                    {
                        int k = 0;
                        Boolean ban = false;
                        for (int j = 0; j < dtCtas.Tables["dtEgresosTC"].Rows.Count; j++)
                            if (dtCtas.Tables["dtEgresosTC"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ban = true;
                                k = j;
                                break;
                            }
                        if (!ban)
                            dtCtas.Tables["dtEgresosTC"].Rows.Add(sNumCta, sDes, sValor, sObser);
                        else
                        {
                            dtCtas.Tables["dtEgresosTC"].Rows[k]["valor"] = sValor;
                            dtCtas.Tables["dtEgresosTC"].Rows[k]["observacion"] = sObser;
                        }
                    }
            }
            Session["dtCtasEITC"] = dtCtas;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje();</script>", false);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INGRESOS EGRESOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR INGRESOS EGRESOS");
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