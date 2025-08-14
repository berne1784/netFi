using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CapaDeDatosNomina;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using System.Data;
using CapaDatosObjetos;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sPVError, sMensaje;
    //string Sysdate = System.DateTime.Now.ToString("dd/MM/yyyy");
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null) { Response.Redirect("~/Default.aspx"); }            

        if (!IsPostBack)
        {
            txtCodTab.Focus();
            grdTablasComunes.DataSource = null;
            grdTablasComunes.DataBind();
            grdCamposTablasComunes.DataSource = null;
            grdCamposTablasComunes.DataBind();
            ListarTablasComunes();
        }

        //ClientScript.RegisterStartupScript(this.GetType(), "myScript", "mostrarInputFileModificado(1);", true);
    }

    void ListarTablasComunes()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).P_LST_Tablas_Comunes("0", out sError);
            grdTablasComunes.DataSource = ds.Tables[0];
            grdTablasComunes.DataBind();
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " Error: ListarTablasComunes()!"); }
    }

    void ListarCamposTablasComunes(string Tabla)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).P_LST_Tablas_Comunes(Tabla, out sError);
            grdCamposTablasComunes.DataSource = ds.Tables[0];
            grdCamposTablasComunes.DataBind();
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " Error: ListarCamposTablasComunes()!"); }        
    }

    void GRABAR_ACTUALIZAR_ELIMINAR(string parametro)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            bool b = (new clsNomina(objGen)).P_MANT_TABLAS_COMUNES(parametro, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodTab.Text, txtDescTab.Text, txtCodCampo.Text,
            txtDescCampo.Text, out sMensaje, out sPVError, out sError);

            if (b && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    btnGuardar.Enabled = false;
                    btnEliminar.Enabled = false;
                }
                else { OKMessageBox1.ShowMessage("Error: " + sPVError); }                
            }
            else { OKMessageBox1.ShowMessage("Error: " + sError); }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " Error: GRABAR_ACTUALIZAR_ELIMINAR()!"); }
    }
    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        GRABAR_ACTUALIZAR_ELIMINAR("GRABAR");
        ListarTablasComunes();
        grdCamposTablasComunes.Visible = true;
        ListarCamposTablasComunes(txtCodTab.Text);
    }

    void omb_NO1ButtonPressed(object sender, EventArgs e) { Response.Redirect("TablasComunes.aspx", true); }

    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        GRABAR_ACTUALIZAR_ELIMINAR("ELIMINAR");
        ListarTablasComunes();
        ListarCamposTablasComunes(txtCodTab.Text);
    }

    void omb_NO2ButtonPressed(object sender, EventArgs e) { Response.Redirect("TablasComunes.aspx", true); }

    protected void ddlPeriodo_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void grdCamposTablasComunes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        String estado = e.CommandName;
        try
        {
            if (estado == "seleccionar")
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdCamposTablasComunes.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdCamposTablasComunes.Rows.Count; i++) { grdCamposTablasComunes.Rows[i].BackColor = System.Drawing.Color.White; }
                grdCamposTablasComunes.Rows[index].BackColor = System.Drawing.Color.Yellow;
                ////////////////////////////////////////////

                txtCodTab.Enabled = false;
                txtCodTab.Text = row.Cells[0].Text;
                txtDescTab.Text = row.Cells[1].Text;
                txtCodCampo.Text = row.Cells[2].Text;
                txtDescCampo.Text = row.Cells[3].Text;

                btnGuardar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " Error: grdCamposTablasComunes_RowCommand()!"); }
    }

    protected void grdTablasComunes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        String estado = e.CommandName;
        try
        {
            if (estado == "seleccionar")
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdTablasComunes.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdTablasComunes.Rows.Count; i++) { grdTablasComunes.Rows[i].BackColor = System.Drawing.Color.White; }

                grdTablasComunes.Rows[index].BackColor = System.Drawing.Color.Yellow;
                ////////////////////////////////////////////

                txtCodTab.Enabled = false;
                grdCamposTablasComunes.Visible = true;
                ListarCamposTablasComunes(row.Cells[0].Text);

                txtCodTab.Text = row.Cells[0].Text;
                txtDescTab.Text = row.Cells[1].Text;                
                txtCodCampo.Text = "";
                txtCodCampo.Focus();
                txtDescCampo.Text = "";

                btnGuardar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " Error: grdTablasComunes_RowCommand()!"); }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TablasComunes.aspx", true);
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea Guardar Los Cambios?");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Esta Seguro De Eliminar El Registro?");
    }
}
