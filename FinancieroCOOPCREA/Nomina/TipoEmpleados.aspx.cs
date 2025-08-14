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
    const string CODIGO_OPCION = "NOM_MANT_TIPO_EMPL";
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
            grdTipoEmpleado.DataSource = null;
            grdTipoEmpleado.DataBind();
            ListarTiposEmpleados();
            SEC_TIPOS_EMPLEADOS();
        }

        //ClientScript.RegisterStartupScript(this.GetType(), "myScript", "mostrarInputFileModificado(1);", true);
    }

    void SEC_TIPOS_EMPLEADOS()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string Empleado = "";
        try
        {
            DataSet ds = (new clsNomina(objGen)).SCL_TIPO_EMPLEADOS(objUse.SCodigoEmp, out Empleado, out sPVError, out sError);
            if (sError.Trim().Length == 0) { txtTipoEmpleado.Text = Empleado; }
            else { OKMessageBox1.ShowMessage("Error AutoGen Codigo Tipo De Empleados: " + sError); }
        }
        catch (Exception ex) 
        { 
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SECUENCIA TIPO EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SECUENCIA TIPO EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void ListarTiposEmpleados()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTipoEmpleado(out sError);
            grdTipoEmpleado.DataSource = ds.Tables[0];
            grdTipoEmpleado.DataBind();
        }
        catch (Exception ex) {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: LISTAR TIPO_EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: LISTAR TIPO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void GrabarEliminarTiposDeEmpleado(string Accion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            bool b = (new clsNomina(objGen)).mant_tipos_de_empleados(Accion, txtTipoEmpleado.Text, txtDescripcion.Text, objUse.SCodigoUser, objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);

            if (b && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    btnGuardar.Enabled = false;
                    btnEliminar.Enabled = false;
                }
                else { 
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR/ELIMINAR TIPO_EMPLEADO! ", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR/ELIMINAR TIPO_EMPLEADO! ");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR/ELIMINAR TIPO_EMPLEADO! ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR/ELIMINAR TIPO_EMPLEADO! ");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR/ELIMINAR TIPO_EMPLEADO! ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR/ELIMINAR TIPO_EMPLEADO! ");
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
        GrabarEliminarTiposDeEmpleado("GRABAR");
        ListarTiposEmpleados();
    }

    void omb_NO1ButtonPressed(object sender, EventArgs e) { Response.Redirect("TiposDeRoles.aspx", true); }

    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarTiposDeEmpleado("ELIMINAR");
        ListarTiposEmpleados();
    }

    void omb_NO2ButtonPressed(object sender, EventArgs e) { Response.Redirect("TipoEmpleados.aspx", true); }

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
                GridViewRow row = grdTipoEmpleado.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdTipoEmpleado.Rows.Count; i++) { grdTipoEmpleado.Rows[i].BackColor = System.Drawing.Color.White; }
                grdTipoEmpleado.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                txtTipoEmpleado.Text = row.Cells[0].Text;
                txtDescripcion.Text = row.Cells[1].Text;

                btnGuardar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }
        catch (Exception ex) {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPO ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPO ROL");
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
        Response.Redirect("TipoEmpleados.aspx", true);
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