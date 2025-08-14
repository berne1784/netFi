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

public partial class configuraciones_MantProdCreditos : System.Web.UI.Page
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
            ListarProdColocaciones();
            ListarGruposSegementos();

            lblCodigoOpcion.Text = "H10_CONFIG_COLOCACIONES";
            lblDescripcionOpcion.Text = "Configuración de Productos Colocaciones";
        }
    }

    void ListarGruposSegementos()
    {
        try
        {
            DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).CargarListaGrupSeg(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlGrupSegmentos.DataValueField = "CODIGO_GRUPO";
                    ddlGrupSegmentos.DataTextField = "DESCRIPCION_GRUPO";

                    ddlGrupSegmentos.DataSource = ds.Tables[0];
                    ddlGrupSegmentos.DataBind();

                    ddlGrupSegmentos_SelectedIndexChanged(null , null);
                }
                else
                {
                    OKMessageBoxPopup1.ShowMessage(sPVError,"MENSAJE BD : LISTAR GRUPOS SEGMENTOS");
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : LISTA GRUPOS SEGMENTOS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : LISTA GRUPOS SEGMENTOS");
        }
    }

    void ListarProdColocaciones()
    {
        try
        {
            DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListProdColocaciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1", out sError);
            if (sError.Length == 0)
            {
                grdProductos.DataSource = ds.Tables[0];
                grdProductos.DataBind();

                for (int i = 0; i < grdProductos.Rows.Count; i++)
                {
                    if (((Label)grdProductos.Rows[i].FindControl("lblEstadoGRD")).Text == "A")
                    {
                        grdProductos.Rows[i].BackColor = System.Drawing.Color.LightGreen;
                    }
                    else
                    {
                        grdProductos.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FA5858");
                    }
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : LISTAR PRODUCTOS COLOCACIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : LISTAR PRODUCTOS COLOCACIONES");
        }
    }

    void GuardarManProdColocaciones()
    {
        try
        {
            if (txtCodProdColocaciones.Text.Length != 0 && txtDesProdColocaciones.Text.Length != 0 && txtCodGrupo.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];

                if ((new clsProductosColocaciones(objGen)).GuardarProdColocaciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, "1",
                                                                                   txtCodProdColocaciones.Text, txtDesProdColocaciones.Text, txtCodGrupo.Text,
                                                                                   lblSolicitud.Text, ddlEstado.SelectedValue,out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (lblSolicitud.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text,lblDescripcionOpcion.Text,"GRABAR_MANT_PRO_CREDITO");
                            OKMessageBoxPopup1.ShowMessage("El Producto se Guardo Exitosamente...");
                            ListarProdColocaciones();
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MANT_PRO_CREDITO");
                            OKMessageBoxPopup1.ShowMessage("El Producto se Elimino Exitosamente...");
                            ListarProdColocaciones();
                        }
                    }
                    else
                    {
                        OKMessageBoxPopup1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR PRODUCTO COLOCACIONES");
                    }
                }
                else
                {
                    OKMessageBoxPopup1.ShowMessage(sError, "ERROR : GUARDAR PRODUCTO COLOCACIONES");
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage("Tiene que Completar los Datos para el Ingreso del Producto...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : GUARDAR PRODUCTO COLOCACIONES");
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
        if (lblActElimina.Text == "1" && txtCodProdColocaciones.Text.Length != 0 && txtDesProdColocaciones.Text.Length != 0 && txtCodGrupo.Text.Length != 0)
        {
            lblSolicitud.Text = null;
            lblSolicitud.Text = "ELIMINAR";
            GuardarManProdColocaciones();

            btnNuevo_Click(null, null);
        }
        else
        {
            OKMessageBoxPopup1.ShowMessage("Tiene que Seleccionar un Producto para la Eliminación");
        }
    }

    
    protected void grdProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblActElimina.Text = null;
            lblActElimina.Text = "1";

            txtCodProdColocaciones.Text = ((Label)grdProductos.SelectedRow.FindControl("lblCodigoProColocacionesGRD")).Text;
            txtDesProdColocaciones.Text = ((Label)grdProductos.SelectedRow.FindControl("lblDesProdColocacionesGRD")).Text;
            ddlGrupSegmentos.SelectedValue = ((Label)grdProductos.SelectedRow.FindControl("lblCodGrupoProdColoGRD")).Text;
            ddlGrupSegmentos_SelectedIndexChanged(null, null);
            ddlEstado.SelectedValue= ((Label)grdProductos.SelectedRow.FindControl("lblEstadoGRD")).Text;
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exceprion : SELECCIONAR PRODUCTOS COLOCACIONES");
        }
    }
    protected void ddlGrupSegmentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodGrupo.Text = ddlGrupSegmentos.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtCodProdColocaciones.Text = null;
        txtDesProdColocaciones.Text = null;
        ddlGrupSegmentos.SelectedIndex = 0;
        ddlGrupSegmentos_SelectedIndexChanged(null, null);
        lblActElimina.Text = null;
        lblSolicitud.Text = null;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        lblActElimina.Text = null;
        lblSolicitud.Text = "GRABAR";
        GuardarManProdColocaciones();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.ShowMessage("¿Esta Seguro de ***ELIMINAR*** el Producto?" +
            "<table border=" + "1px" + ">" +
                    "<tr>" +
                        "<td>" +
                            "Codigo" +
                        "</td>" +
                        "<td>" +
                            "Descripción" +
                        "</td>" +
                         "<td>" +
                            "Cod. Crupo" +
                        "</td>" +
                    "</tr>" +

                    "<tr>" +
                        "<td>" +
                            txtCodProdColocaciones.Text +
                        "</td>" +
                        "<td>" +
                            txtDesProdColocaciones.Text +
                        "</td>" +
                        "<td>" +
                            txtCodGrupo.Text +
                        "</td>" +
                    "</tr>" +
                    "</table>");
    }
}