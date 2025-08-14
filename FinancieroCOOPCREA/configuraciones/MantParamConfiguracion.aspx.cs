using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDatosDAL;
using CapaDeDatosSeguridades;

public partial class configuraciones_MantParamConfiguracion : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.SIButtonPressed += new UserControls_SINOMessageBoxPopup.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            ListarParamConfig();

            lblCodigoOpcion.Text = "H10_CONFIG_COLOCACIONES";
            lblDescripcionOpcion.Text = "Configuración de Productos Colocaciones";
        }
    }

    void ListarParamConfig()
    {
        try
        {
            DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListParamConfiguracion(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdParamDisponibles.DataSource = ds.Tables[0];
                grdParamDisponibles.DataBind();
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : LISTAR PARAMETROS DISPONIBLES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : LISTAR PARAMETROS DISPONIBLES");
        }
    }

    void GuardarManParametros()
    {
        try
        {
            if (txtCodRubro.Text.Length != 0 && txtDesRubro.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];

                if ((new clsProductosColocaciones(objGen)).GuardarParamConfiguracion(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodRubro.Text, txtDesRubro.Text, lblSoliParametro.Text, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (lblSoliParametro.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text,lblDescripcionOpcion.Text,"GRABAR_MANT_PARAM_CONFIG");
                            OKMessageBoxPopup1.ShowMessage("El Parametro se Guardo Exitosamente...");
                            ListarParamConfig();
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_mANT_PARAM_CONFIG");
                            OKMessageBoxPopup1.ShowMessage("El Parametro se Elimino Exitosamente...");
                            ListarParamConfig();
                        }
                    }
                    else
                    {
                        OKMessageBoxPopup1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR PARAMETROS CONFIGURACION");
                    }
                }
                else
                {
                    OKMessageBoxPopup1.ShowMessage(sError, "ERROR : GUARDAR PARAMETROS CONFIGURACION");
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage("Tiene que Completar los Datos para el Ingreso del Parametro...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : GUARDAR PARAMETROS CONFIGURACION");
        }
    }

    public void Auditoria(string sCodOpcion, string sDescripOpcioc, string sAccion)
    {
        try
        {
            if ((new clsAuditoria((objGeneral)Session["servidor"])).GuardarAuditoria(((objUsario)Session["usuarios"]).SCodigoUser, sCodOpcion, sDescripOpcioc,
                                                                                                        sAccion, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBoxPopup1.ShowMessage(sPVError, "MENSAJE BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        if (lblEliminaParam.Text == "1" && txtCodRubro.Text.Length != 0 && txtDesRubro.Text.Length != 0)
        {
            lblSoliParametro.Text = null;
            lblSoliParametro.Text = "ELIMINAR";
            GuardarManParametros();

            btnNuevo_Click(null, null);
        }
        else
        {
            OKMessageBoxPopup1.ShowMessage("Tiene que Seleccionar un Parametro para la Eliminación");
        }
    }

    protected void grdParamDisponibles_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {           
            try
            {
                lblEliminaParam.Text = "1";

                for (int i = 0; i < grdParamDisponibles.Rows.Count; i++)
                    grdParamDisponibles.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdParamDisponibles.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodRubro.Text = ((Label)grdParamDisponibles.Rows[rowNum].FindControl("lblCodColocacionGRD")).Text;
                txtDesRubro.Text = ((Label)grdParamDisponibles.Rows[rowNum].FindControl("lblDesColocacionGRD")).Text;
               
            }
            catch (Exception ex)
            {
                OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : SELECCIONAR PARAMETROS");
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtDesRubro.Text = null;
        txtCodRubro.Text = null;
        lblSoliParametro.Text = null;
        lblEliminaParam.Text = null;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblSoliParametro.Text = null;
        lblEliminaParam.Text = null;
        lblSoliParametro.Text = "GRABAR";
        GuardarManParametros();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.ShowMessage("¿Esta Seguro de **ELIMINAR** el Parametro?" +
            "<table border=" + "1px" + ">" +
                   "<tr>" +
                       "<td>" +
                           "Codigo" +
                       "</td>" +
                       "<td>" +
                           "Descripción" +
                       "</td>" +
                   "</tr>" +

                   "<tr>" +
                       "<td>" +
                           txtCodRubro.Text +
                       "</td>" +
                       "<td>" +
                           txtDesRubro.Text +
                       "</td>" +
                   "</tr>" +
                   "</table>");
    }
}