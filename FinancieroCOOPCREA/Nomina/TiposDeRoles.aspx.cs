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
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sPVError, sMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_MAT_TIPO_ROL";
    //string Sysdate = System.DateTime.Now.ToString("dd/MM/yyyy");
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptResourceDefinition myScriptResDef = new ScriptResourceDefinition();
        myScriptResDef.Path = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.DebugPath = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.min.js";
        myScriptResDef.CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.js";
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", null, myScriptResDef);

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null) { Response.Redirect("~/Default.aspx"); }

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            grdTipoRol.DataSource = null;
            grdTipoRol.DataBind();
            ListarTiposRoles();
            SEC_TIPOS_DE_ROLES();
            ListarPeriodicidad();
        }

        //ClientScript.RegisterStartupScript(this.GetType(), "myScript", "mostrarInputFileModificado(1);", true);
    }
    void SEC_TIPOS_DE_ROLES()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string secuencial = "";
        try
        {
            DataSet ds = (new clsNomina(objGen)).SCL_TIPOS_DE_ROLES(objUse.SCodigoEmp, out secuencial, out sPVError, out sError);
            if (sError.Trim().Length == 0) { txtTipoRol.Text = secuencial; }
            else { OKMessageBox1.ShowMessage("Error AutoGen Codigo Tipo De Rol: " + sError); }                
        }
        catch (Exception ex) { 

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SECUENCIA TIPO ROLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SECUENCIA TIPO ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }        
    }
    void ListarTiposRoles()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTiposRoles(objUse.SCodigoEmp, out sError);
            grdTipoRol.DataSource = ds.Tables[0];
            grdTipoRol.DataBind();
        }
        catch (Exception ex) {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: LISTAR TIPO ROLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: LISTAR TIPOS ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }        
    }

    void ListarPeriodicidad()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarPeriodicidad(objUse.SCodigoEmp, out sError);
            ddlPeriodo.DataValueField = "CODIGO";
            ddlPeriodo.DataTextField = "DESCRIPCION";
            ddlPeriodo.DataSource = ds.Tables[0];
            ddlPeriodo.DataBind();
            ddlPeriodo_SelectedIndexChanged(null, null);
        }
        catch (Exception ex) {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: LISTAR PERIODICIDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: LISTAR PERIODICIDAD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }        
    }

    void GrabarEliminarTiposDeRol(string Accion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            bool b = (new clsNomina(objGen)).mant_tipos_de_rol(Accion, txtTipoRol.Text, txtDescripcion.Text, ddlPeriodo.SelectedValue, txtFecha.CalendarDateString, objUse.SCodigoUser, objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);

            if (b && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    btnGuardar.Enabled = false;
                    btnEliminar.Enabled = false;
                }
                else {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR/ELIMINAR TIPO_ROL! ", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR/ELIMINAR TIPO_ROL! ");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }                
            }
            else {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR/ELIMINAR TIPO_ROL! ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR/ELIMINAR TIPO_ROL! ");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }            
        }
        catch (Exception ex) {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR/ELIMINAR TIPO_ROL! ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR/ELIMINAR TIPO_ROL! ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }        
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarTiposDeRol("GRABAR");
        ListarTiposRoles();
    }

    void omb_NO1ButtonPressed(object sender, EventArgs e) { Response.Redirect("TiposDeRoles.aspx", true); }    

    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarTiposDeRol("ELIMINAR");
        ListarTiposRoles();
    }

    void omb_NO2ButtonPressed(object sender, EventArgs e) { Response.Redirect("TiposDeRoles.aspx", true); }    

    protected void ddlPeriodo_SelectedIndexChanged(object sender, EventArgs e) { }    

    protected void grdTipoRol_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        String estado = e.CommandName;
        try
        {
            if (estado == "seleccionar")
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdTipoRol.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdTipoRol.Rows.Count; i++) { grdTipoRol.Rows[i].BackColor = System.Drawing.Color.White; }                
                grdTipoRol.Rows[index].BackColor = System.Drawing.Color.Yellow;
                ////////////////////////////////////////////

                txtTipoRol.Enabled = false;
                txtTipoRol.Text = row.Cells[0].Text;
                txtDescripcion.Text = row.Cells[1].Text;
                ddlPeriodo.SelectedValue = row.Cells[2].Text;
                txtFecha.CalendarDate = Convert.ToDateTime(row.Cells[3].Text);

                btnGuardar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }
        catch (Exception ex) {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPO ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TIPO ROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TiposDeRoles.aspx", true);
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