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

public partial class Credito_frmPlanCuentasInfFinanciera : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "frmPlanCuentasInfFinanciera";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_PLAN_CTAS_INF_FINANCIERA(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    grdCuentas.DataSource = dt.Tables[0];
                    grdCuentas.DataBind();
                    DataSet dtCtas = (DataSet)Session["dtCtas"];
                    if (dtCtas == null || dtCtas.Tables["dtActivos"] == null || dtCtas.Tables["dtPasivos"] == null)
                        return;
                    for (int i = 0; i < grdCuentas.Rows.Count; i++)
                    {
                        string sNumCta = ((TextBox)grdCuentas.Rows[i].Cells[0].FindControl("txtCodCta")).Text;
                        for (int j = 0; j < dtCtas.Tables["dtActivos"].Rows.Count; j++)
                        {
                            if (dtCtas.Tables["dtActivos"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text = dtCtas.Tables["dtActivos"].Rows[j]["valor"].ToString();
                                ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text = dtCtas.Tables["dtActivos"].Rows[j]["observacion"].ToString();
                            }
                        }
                        for (int j = 0; j < dtCtas.Tables["dtPasivos"].Rows.Count; j++)
                        {
                            if (dtCtas.Tables["dtPasivos"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text = dtCtas.Tables["dtPasivos"].Rows[j]["valor"].ToString();
                                ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text = dtCtas.Tables["dtPasivos"].Rows[j]["observacion"].ToString();
                            }
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS INFORMACIÓN FINANCIERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS INFORMACIÓN FINANCIERA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS INFORMACIÓN FINANCIERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS INFORMACIÓN FINANCIERA");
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
            DataSet dtCtas = (DataSet)Session["dtCtas"];
            for (int i = 0; i < grdCuentas.Rows.Count; i++)
            {
                string sNumCta = ((TextBox)grdCuentas.Rows[i].Cells[0].FindControl("txtCodCta")).Text;
                string sDes = ((TextBox)grdCuentas.Rows[i].Cells[1].FindControl("txtDescripcion")).Text;
                string sValor = ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text;
                string sObser = ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text;
                string sTipo = ((TextBox)grdCuentas.Rows[i].Cells[4].FindControl("txtTipo")).Text;
                if (Convert.ToDecimal(sValor) > 0)
                    if (sTipo.Equals("A"))
                    {
                        int k = 0;
                        Boolean ban = false;
                        for (int j = 0; j < dtCtas.Tables["dtActivos"].Rows.Count; j++)
                            if (dtCtas.Tables["dtActivos"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ban = true;
                                k = j;
                                break;
                            }
                        if (!ban)
                            dtCtas.Tables["dtActivos"].Rows.Add(sNumCta, sDes, sValor, sObser);
                        else
                        {
                            dtCtas.Tables["dtActivos"].Rows[k]["valor"] = sValor;
                            dtCtas.Tables["dtActivos"].Rows[k]["observacion"] = sObser;
                        }
                    }
                    else
                    {
                        int k = 0;
                        Boolean ban = false;
                        for (int j = 0; j < dtCtas.Tables["dtPasivos"].Rows.Count; j++)
                            if (dtCtas.Tables["dtPasivos"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ban = true;
                                k = j;
                                break;
                            }
                        if (!ban)
                            dtCtas.Tables["dtPasivos"].Rows.Add(sNumCta, sDes, sValor, sObser);
                        else
                        {
                            dtCtas.Tables["dtPasivos"].Rows[k]["valor"] = sValor;
                            dtCtas.Tables["dtPasivos"].Rows[k]["observacion"] = sObser;
                        }
                    }
            }
            Session["dtCtas"] = dtCtas;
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INFORMACIÓN FINANCIERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR INFORMACIÓN FINANCIERA");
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