using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Credito_frmPlanCuentasFlujoCaja : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "frmPlanCuentasFlujoCaja";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_PLAN_CTAS_ING_EGR(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    grdCuentas.DataSource = dt.Tables[0];
                    grdCuentas.DataBind();
                    DataSet dtCtas = (DataSet)Session["dtCtasEI"];
                    if (dtCtas == null || dtCtas.Tables["dtIngresos"] == null || dtCtas.Tables["dtEgresos"] == null)
                        return;
                    for (int i = 0; i < grdCuentas.Rows.Count; i++)
                    {
                        string sNumCta = ((TextBox)grdCuentas.Rows[i].Cells[0].FindControl("txtCodCta")).Text;
                        for (int j = 0; j < dtCtas.Tables["dtIngresos"].Rows.Count; j++)
                        {
                            if (dtCtas.Tables["dtIngresos"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text = dtCtas.Tables["dtIngresos"].Rows[j]["valor"].ToString();
                                ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text = dtCtas.Tables["dtIngresos"].Rows[j]["observacion"].ToString();
                            }
                        }
                        for (int j = 0; j < dtCtas.Tables["dtEgresos"].Rows.Count; j++)
                        {
                            if (dtCtas.Tables["dtEgresos"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text = dtCtas.Tables["dtEgresos"].Rows[j]["valor"].ToString();
                                ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text = dtCtas.Tables["dtEgresos"].Rows[j]["observacion"].ToString();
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
    protected void cmdCargar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dtCtas = (DataSet)Session["dtCtasEI"];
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
                        for (int j = 0; j < dtCtas.Tables["dtIngresos"].Rows.Count; j++)
                            if (dtCtas.Tables["dtIngresos"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ban = true;
                                k = j;
                                break;
                            }
                        if (!ban)
                            dtCtas.Tables["dtIngresos"].Rows.Add(sNumCta, sDes, sValor, sObser);
                        else
                        {
                            dtCtas.Tables["dtIngresos"].Rows[k]["valor"] = sValor;
                            dtCtas.Tables["dtIngresos"].Rows[k]["observacion"] = sObser;
                        }
                    }
                    else
                    {
                        int k = 0;
                        Boolean ban = false;
                        for (int j = 0; j < dtCtas.Tables["dtEgresos"].Rows.Count; j++)
                            if (dtCtas.Tables["dtEgresos"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ban = true;
                                k = j;
                                break;
                            }
                        if (!ban)
                            dtCtas.Tables["dtEgresos"].Rows.Add(sNumCta, sDes, sValor, sObser);
                        else
                        {
                            dtCtas.Tables["dtEgresos"].Rows[k]["valor"] = sValor;
                            dtCtas.Tables["dtEgresos"].Rows[k]["observacion"] = sObser;
                        }
                    }
            }
            Session["dtCtasEI"] = dtCtas;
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