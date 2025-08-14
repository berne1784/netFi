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

public partial class TarjetasCredito_PopupTCPlanCuentasInfFinanciera : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupTCPlanCuentasInfFinanciera";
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
                    DataSet dtCtasTC = (DataSet)Session["dtCtasTC"];
                    if (dtCtasTC == null || dtCtasTC.Tables["dtActivosTC"] == null || dtCtasTC.Tables["dtPasivosTC"] == null)
                        return;
                    for (int i = 0; i < grdCuentas.Rows.Count; i++)
                    {
                        string sNumCta = ((TextBox)grdCuentas.Rows[i].Cells[0].FindControl("txtCodCta")).Text;
                        for (int j = 0; j < dtCtasTC.Tables["dtActivosTC"].Rows.Count; j++)
                        {
                            if (dtCtasTC.Tables["dtActivosTC"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text = dtCtasTC.Tables["dtActivosTC"].Rows[j]["valor"].ToString();
                                ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text = dtCtasTC.Tables["dtActivosTC"].Rows[j]["observacion"].ToString();
                            }
                        }
                        for (int j = 0; j < dtCtasTC.Tables["dtPasivosTC"].Rows.Count; j++)
                        {
                            if (dtCtasTC.Tables["dtPasivosTC"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ((TextBox)grdCuentas.Rows[i].Cells[2].FindControl("txtValor")).Text = dtCtasTC.Tables["dtPasivosTC"].Rows[j]["valor"].ToString();
                                ((TextBox)grdCuentas.Rows[i].Cells[3].FindControl("txtObservacion")).Text = dtCtasTC.Tables["dtPasivosTC"].Rows[j]["observacion"].ToString();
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
            DataSet dtCtasTC = (DataSet)Session["dtCtasTC"];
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
                        for (int j = 0; j < dtCtasTC.Tables["dtActivosTC"].Rows.Count; j++)
                            if (dtCtasTC.Tables["dtActivosTC"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ban = true;
                                k = j;
                                break;
                            }
                        if (!ban)
                            dtCtasTC.Tables["dtActivosTC"].Rows.Add(sNumCta, sDes, sValor, sObser);
                        else
                        {
                            dtCtasTC.Tables["dtActivosTC"].Rows[k]["valor"] = sValor;
                            dtCtasTC.Tables["dtActivosTC"].Rows[k]["observacion"] = sObser;
                        }
                    }
                    else
                    {
                        int k = 0;
                        Boolean ban = false;
                        for (int j = 0; j < dtCtasTC.Tables["dtPasivosTC"].Rows.Count; j++)
                            if (dtCtasTC.Tables["dtPasivosTC"].Rows[j]["codigo"].ToString().Equals(sNumCta))
                            {
                                ban = true;
                                k = j;
                                break;
                            }
                        if (!ban)
                            dtCtasTC.Tables["dtPasivosTC"].Rows.Add(sNumCta, sDes, sValor, sObser);
                        else
                        {
                            dtCtasTC.Tables["dtPasivosTC"].Rows[k]["valor"] = sValor;
                            dtCtasTC.Tables["dtPasivosTC"].Rows[k]["observacion"] = sObser;
                        }
                    }
            }
            Session["dtCtasTCTC"] = dtCtasTC;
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