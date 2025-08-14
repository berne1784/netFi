using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "Q_7CFRMCIERRE_ANUAL";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        lblMensajeMoneda.Text = "";
        DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, "", "", out sError);
        cmbTipoDoc.DataValueField = "tip_doc_codigo";
        cmbTipoDoc.DataTextField = "tip_doc_descripcion";
        cmbTipoDoc.DataSource = dt.Tables[0];
        cmbTipoDoc.DataBind();
        cmbTipoDoc_SelectedIndexChanged(null, null);

    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMensajeMoneda.Text = "";
            cmbMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeMoneda.Text = "No Existe la Moneda";
        }
    }
    protected void txtTipoDoc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoDoc.SelectedValue = txtTipoDoc.Text;
            lblMensajeTipoDoc.Text = "";
            cmbTipoDoc_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeTipoDoc.Text = "No Existe la Tipo Documento";
        }
    }
    protected void cmbTipoDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = cmbTipoDoc.SelectedValue.ToString();
    }
    
    protected void cmdCTAP_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCtaPerdida.Text.Length == 0)
            {
                lblNomCuentaPlanP.Text = "Cuenta En Blanco";
                return;
            }
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, cmbMoneda.SelectedValue.ToString(), "3",
                                                                                                            txtCtaPerdida.Text, "", "C", out sError);
            lblNomCuentaPlanP.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
        }
        catch
        {
            lblNomCuentaPlanP.Text = "Cuenta No Existe";
        }
    }
    protected void cmdCTAU_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCtaUtilidad.Text.Length == 0)
            {
                lblNomCuentaPlanU.Text = "Cuenta En Blanco";
                return;
            }
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, cmbMoneda.SelectedValue.ToString(), "3",
                                                                                                            txtCtaUtilidad.Text, "", "C", out sError);
            lblNomCuentaPlanU.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
        }
        catch
        {
            lblNomCuentaPlanU.Text = "Cuenta No Existe";
        }
    }
    protected void cmdProcesar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCtaPerdida.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Cta de Perdida en Blanco");
                return;
            }
            if (txtCtaUtilidad.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Cta de Utilidad en Blanco");
                return;
            }
            string sCodigo_Error;
            if ((new clsCierre((objGeneral)Session["servidor"])).GuardarCierreAnual(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoPer, cmbTipoDoc.SelectedValue,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                   txtCtaPerdida.Text, txtCtaUtilidad.Text, out sCodigo_Error, out sError))
            {
                if (sCodigo_Error.Trim().Length == 0)
                    OKMessageBox1.ShowMessage("Proceso Exitosamente");
                else
                    //OKMessageBox1.ShowMessage(sCodigo_Error, "MENSAJE BD : PROCESAR CIERRE ANUAL");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : PROCESAR CIERRE ANUAL", sCodigo_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : PROCESAR CIERRE ANUAL");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PROCESAR CIERRE ANUAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PROCESAR CIERRE ANUAL");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PROCESAR CIERRE ANUAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PROCESAR CIERRE ANUAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCtaP_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=" + cmbMoneda.SelectedValue.ToString() + "&textoretorno=hdP";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkay()";
        ModalPopupExtender1.OnCancelScript = "Cancelar()";
        ModalPopupExtender1.Show();
    }

    protected void btnCtaU_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=" + cmbMoneda.SelectedValue.ToString() + "&textoretorno=hdU";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkay1()";
        ModalPopupExtender1.OnCancelScript = "Cancelar1()";
        ModalPopupExtender1.Show();
    }
}