using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using System.Data;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "P5_CFRM_DOCUMENTOS";

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensaje;
        if((new clsTipoDocumento((objGeneral)Session["servidor"])).GrabarDatos(((objUsario)Session["usuarios"]).SCodigoUser,((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, cmbMoneda.SelectedValue,
                                                                               txtCodigo.Text,txtDescripcion.Text,txtDocParteInicial.Text,txtNumero.Text,txtCuentaParaSuma.Text,
                                                                               txtConCodigo.Text,optCredDed.SelectedValue,txtCual.Text,txtRetencion.Text, txtContable.Text,
                                                                               "GRABAR",out sMensaje,out sPV_Error, out sError))
        {
            if (sPV_Error.Length == 0)
            {
                lblMensaje.Text = sMensaje;
            }
            else
            {
                //lblMensaje.Text = sPV_Error;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR 1", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "MENSAJE_BD : GUARDAR 1: " + sMensajeAUDI;
                    return;
                }
                else
                {
                    lblMensaje.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                    return;
                }
            }
        }
        else
        {
            //lblMensaje.Text=sError;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR 1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "ERROR : GUARDAR 1: " + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensaje.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                return;
            }
        }
    }
    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sMensaje;
        if ((new clsTipoDocumento((objGeneral)Session["servidor"])).GrabarDatos(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, cmbMoneda.SelectedValue,
                                                                               txtCodigo.Text, txtDescripcion.Text, txtDocParteInicial.Text, txtNumero.Text, txtCuentaParaSuma.Text,
                                                                               txtConCodigo.Text, optCredDed.SelectedValue, txtCual.Text, txtRetencion.Text, txtContable.Text,
                                                                               "ELIMINAR", out sMensaje,out sPV_Error,out sError))
        {
            if (sPV_Error.Length == 0)
            {
                ibNuevo_Click(null, null);
                lblMensaje.Text = sMensaje;
            }
            else
            {
                //lblMensaje.Text = sPV_Error;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "MENSAJE_BD : GUARDAR " + sMensajeAUDI;
                    return;
                }
                else
                {
                    lblMensaje.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                    return;
                }
            }
        }
        else
        {
            //lblMensaje.Text = sError;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "ERROR : GUARDAR: " + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensaje.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                return;
            }
        }
    }
    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            DataTable dtTipoCuenta = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosTipoCuentas(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, out sError).Tables[0];

            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                     ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            if (sError.Length == 0)
            {
                cmbMonedaBus.DataValueField = "mon_codigo";
                cmbMonedaBus.DataTextField = "mon_descripcion";
                cmbMonedaBus.DataSource = dt.Tables[0];
                cmbMonedaBus.DataBind();
                cmbMoneda.DataValueField = "mon_codigo";
                cmbMoneda.DataTextField = "mon_descripcion";
                cmbMoneda.DataSource = dt.Tables[0];
                cmbMoneda.DataBind();
                ibNuevo_Click(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "ERROR : MONEDA: " + sMensajeAUDI;
                    return;
                }
                else
                {
                    lblMensaje.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                    return;
                }
            }
        }
    }
    protected void grdBancos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoBanco = ((Label)grdTipoDocumentos.Rows[rowNum].FindControl("lblCodigo")).Text;
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                     ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, cmbMonedaBus.SelectedValue,
                                                                                     sCodigoBanco, "", out sError);
            txtCodigo.Text = dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString();
            txtDescripcion.Text = dt.Tables[0].Rows[0]["tip_doc_descripcion"].ToString();
            txtDocParteInicial.Text = dt.Tables[0].Rows[0]["tip_doc_parte_ini"].ToString();
            txtNumero.Text = dt.Tables[0].Rows[0]["tip_doc_numero"].ToString();
            txtCuentaParaSuma.Text = dt.Tables[0].Rows[0]["tip_doc_cueparasum"].ToString();
            txtConCodigo.Text = dt.Tables[0].Rows[0]["tip_con_codigo"].ToString();
            optCredDed.SelectedValue = dt.Tables[0].Rows[0]["tip_doc_cre_deb"].ToString();
            txtCual.Text = dt.Tables[0].Rows[0]["tip_doc_cual"].ToString();
            txtRetencion.Text = dt.Tables[0].Rows[0]["tip_doc_retencion"].ToString();
            txtContable.Text = dt.Tables[0].Rows[0]["tip_doc_contable"].ToString();
            cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["mon_codigo"].ToString();
        }
    }
    protected void cmdBusca_Click(object sender, ImageClickEventArgs e)
    {
        DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                 ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, cmbMonedaBus.SelectedValue,
                                                                                 "", txtDescripcionBus.Text, out sError);
        lblmensa.Text = dt.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";
        grdTipoDocumentos.DataSource = dt.Tables[0];
        grdTipoDocumentos.DataBind();
    }
    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        txtCodigo.Text = "";
        txtDescripcion.Text = "";
    }
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Desea Guardar esta información?","Contabilidad");
    }

    protected void ibBorra_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Desea Eliminar esta información?", "Contabilidad");
    }
}