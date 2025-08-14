using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCredito;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Credito_PopupCreditosGarantizados : System.Web.UI.Page
{
    string sError, sIdentificacion, sCodigoSocio, sTipo, sCodigoPlazo, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupCreditosGarantizados";




    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiquetas;

            sIdentificacion = Request.QueryString["sIdentificacion"];
            sCodigoSocio = Request.QueryString["sCodigoSocio"];
            sCodigoPlazo = Request.QueryString["sCodigoPlazo"];
            sTipo = Request.QueryString["sTipo"];
            

            if (sTipo == "GA")
            {
                CreditoGarantesPropiosGaran(sIdentificacion, out sMensajeError, out sEtiquetas);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            if (sTipo == "HI")
            {
                CreditoHipotePropiosGaran(sCodigoSocio, sIdentificacion, out sMensajeError, out sEtiquetas);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            if (sTipo == "PR")
            {
                CreditoPredariosPropiosGaran(sCodigoSocio, sIdentificacion, out sMensajeError, out sEtiquetas);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            if (sTipo == "CP")
            {
                CreditoPolizaPropiosGaran(sCodigoSocio,sCodigoPlazo, out sMensajeError, out sEtiquetas);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            SumasaldosCapital(out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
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

    private void CreditoGarantesPropiosGaran(string sIdentificacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).BuscaCredGarantiasPropGaran(((objUsario)Session["usuarios"]).SCodigoEmp,sIdentificacion,
                                                                                                            out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditosPropios.DataSource = ds.Tables[0];
                    grdCreditosPropios.DataBind();

                    grdCredGarantizados.DataSource = ds.Tables[1];
                    grdCredGarantizados.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD : CRÉDIOS PROPIOS Y GARANTIZADOS GARANTES");
                }
            }
            else
            {
                sEtiqueta = "ERROR : CRÉDIOS PROPIOS Y GARANTIZADOS GARANTES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CRÉDIOS PROPIOS Y GARANTIZADOS GARANTES";
            sMensajeError = "" + ex;
        }
    }

    private void CreditoHipotePropiosGaran(string sCodigoSocio, string sIdentificacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).BuscaCredGarantiasPropGaranHipo(((objUsario)Session["usuarios"]).SCodigoEmp,sCodigoSocio, sIdentificacion,
                                                                                                            out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditosPropios.DataSource = ds.Tables[0];
                    grdCreditosPropios.DataBind();

                    grdCredGarantizados.DataSource = ds.Tables[1];
                    grdCredGarantizados.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD : CRÉDIOS PROPIOS Y GARANTIZADOS HIPOTECARIOS");
                }
            }
            else
            {
                sEtiqueta = "ERROR : CRÉDIOS PROPIOS Y GARANTIZADOS HIPOTECARIOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CRÉDIOS PROPIOS Y GARANTIZADOS HIPOTECARIOS";
            sMensajeError = "" + ex;
        }
    }

    private void CreditoPredariosPropiosGaran(string sCodigoSocio, string sIdentificacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).BuscaCredGarantiasPropGaranPren(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSocio, sIdentificacion,
                                                                                                            out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditosPropios.DataSource = ds.Tables[0];
                    grdCreditosPropios.DataBind();

                    grdCredGarantizados.DataSource = ds.Tables[1];
                    grdCredGarantizados.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD : CRÉDIOS PROPIOS Y GARANTIZADOS HIPOTECARIOS");
                }
            }
            else
            {
                sEtiqueta = "ERROR : CRÉDIOS PROPIOS Y GARANTIZADOS HIPOTECARIOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CRÉDIOS PROPIOS Y GARANTIZADOS HIPOTECARIOS";
            sMensajeError = "" + ex;
        }
    }

    private void CreditoPolizaPropiosGaran(string sCodigoSocio, string sCodigoPlazo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).BuscaCredGarantiasPropGaranPoli(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSocio,sCodigoPlazo,
                                                                                                            out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditosPropios.DataSource = ds.Tables[0];
                    grdCreditosPropios.DataBind();

                    grdCredGarantizados.DataSource = ds.Tables[1];
                    grdCredGarantizados.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD : CRÉDIOS PROPIOS Y GARANTIZADOS POLIZA");
                }
            }
            else
            {
                sEtiqueta = "ERROR : CRÉDIOS PROPIOS Y GARANTIZADOS POLIZA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CRÉDIOS PROPIOS Y GARANTIZADOS POLIZA";
            sMensajeError = "" + ex;
        }
    }

    private void SumasaldosCapital(out string sMensajeErro, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeErro = "";

        try
        {
            lblTotalSaldoCapitalPropio.Text = "0.00";
            lblSaldoCapitalGarantizado.Text = "0.00";
            for (int i = 0; i < grdCreditosPropios.Rows.Count; i++)
                lblTotalSaldoCapitalPropio.Text = Convert.ToDecimal(Convert.ToDecimal(lblTotalSaldoCapitalPropio.Text) + Convert.ToDecimal(((Label)grdCreditosPropios.Rows[i].FindControl("lblSaldoCapitalGRDCREDPRO")).Text)).ToString("######,##0.00");

            for(int i=0;i<grdCredGarantizados.Rows.Count;i++)
                lblSaldoCapitalGarantizado.Text = Convert.ToDecimal(Convert.ToDecimal(lblSaldoCapitalGarantizado.Text) + Convert.ToDecimal(((Label)grdCredGarantizados.Rows[i].FindControl("lblSaldoCapitalGRDGARAN")).Text)).ToString("######,##0.00");

        }
        catch(Exception ex)
        {
            sEtiqueta = "Exception : SUMA SALDOS CAPITAL";
            sMensajeErro = "" + ex;
        }
    }
}