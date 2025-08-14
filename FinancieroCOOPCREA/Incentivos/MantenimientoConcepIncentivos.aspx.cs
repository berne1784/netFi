using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosIncentivos;
using CapaDeValidacion;

public partial class Incentivos_MantenimientoConcepIncentivos : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "I2_MAN_CONCEP_INCENTIVOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            txtCodConcepto.Focus();
            ListarAplicantes();
            ListarConcepIncentivos();
        }
    }

    void ListarAplicantes()
    {
        try
        {
            DataSet dt = (new clsIncentivos((objGeneral)Session["servidor"])).CargarLSTAplicantes(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlCodAplicante.DataValueField = "CODIGO_APLICANTE";
                    ddlCodAplicante.DataTextField = "DESCRIPCION";

                    ddlCodAplicante.DataSource = dt.Tables[0];
                    ddlCodAplicante.DataBind();

                    ddlCodAplicante_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR APLICANTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR APLICANTES");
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
      
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR APLICANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR APLICANTES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR APLICANTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR APLICANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarConcepIncentivos()
    {
        try
        {
            DataSet dt = (new clsIncentivos((objGeneral)Session["servidor"])).CargarLSTConceptoIncentivo(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {

                    grdConceptosIncentivos.DataSource = dt.Tables[0];
                    grdConceptosIncentivos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR CONCEPTOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR CONCEPTOS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CONCEPTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CONCEPTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CONCEPTOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CONCEPTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }


    void GrabarConceptos()
    {
        try
        {
            string Mensaje;
            if ((new clsIncentivos((objGeneral)Session["servidor"])).GrabarConceptoIncentivos(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodConcepto.Text,txtDecripcion.Text,
                                                                                              txtDetCalculo.Text,txtCodAplicante.Text, out Mensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListarConcepIncentivos();
                    txtCodConcepto.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CONCEPTOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CONCEPTOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CONCEPTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CONCEPTOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CONCEPTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CONCEPTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        GrabarConceptos();

        omb_NO1ButtonPressed(null, null);
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        txtCodConcepto.Focus();
        txtCodConcepto.Enabled = true;
        txtCodConcepto.Text = null;
        txtDecripcion.Text = null;
        txtDetCalculo.Text = null;
        ddlCodAplicante.SelectedIndex = 0;
        ddlCodAplicante_SelectedIndexChanged(null, null);
    }

    protected void grdConceptosIncentivos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdConceptosIncentivos.Rows.Count; i++)
                    grdConceptosIncentivos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdConceptosIncentivos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodConcepto.Enabled = false;

                txtCodConcepto.Text = ((Label)grdConceptosIncentivos.Rows[rowNum].FindControl("lblCodConcepGRD")).Text;
                txtDecripcion.Text = ((Label)grdConceptosIncentivos.Rows[rowNum].FindControl("lblDescripConceoGRD")).Text;
                txtDetCalculo.Text = ((Label)grdConceptosIncentivos.Rows[rowNum].FindControl("lblDepCalculoGRD")).Text;
                ddlCodAplicante.SelectedValue = ((Label)grdConceptosIncentivos.Rows[rowNum].FindControl("lblCodAplicanteGRD")).Text;
                ddlCodAplicante_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR APLICANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR APLICANTES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdConceptosIncentivos.Rows.Count; i++)
                    grdConceptosIncentivos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdConceptosIncentivos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodConcepto.Text = ((Label)grdConceptosIncentivos.Rows[rowNum].FindControl("lblCodConcepGRD")).Text;
                txtDecripcion.Text = ((Label)grdConceptosIncentivos.Rows[rowNum].FindControl("lblDescripConceoGRD")).Text;
                txtDetCalculo.Text = ((Label)grdConceptosIncentivos.Rows[rowNum].FindControl("lblDepCalculoGRD")).Text;
                ddlCodAplicante.SelectedValue = ((Label)grdConceptosIncentivos.Rows[rowNum].FindControl("lblCodAplicanteGRD")).Text;
                ddlCodAplicante_SelectedIndexChanged(null, null);

                SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar el Concepto? <br> <br>" +
                        "<table border=" + "1px" + ">" +
                        "<tr>" +
                            "<td>" +
                                "Codigo Concepto" +
                            "</td>" +
                            "<td>" +
                                "Descripción" +
                            "</td>" +
                        "</tr>" +

                        "<tr>" +
                            "<td>" +
                                txtCodConcepto.Text +
                            "</td>" +
                            "<td>" +
                                txtDecripcion.Text +
                            "</td>" +
                        "</tr>" +
                        "</table>");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR APLICANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR APLICANTES");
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
    protected void ddlCodAplicante_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodAplicante.Text = ddlCodAplicante.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Incentivos/MantenimientoConcepIncentivos.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtCodConcepto.Text.Length != 0 && txtDecripcion.Text.Length != 0 && txtDetCalculo.Text.Length != 0 && txtCodConcepto.Text.Length != 0)
        {
            lblAccion.Text = null;
            lblAccion.Text = "GRABAR";
            GrabarConceptos();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Completar los Datos...");
        }
    }
}