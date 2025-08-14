using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Nomina_DefTipEmpleadoPorTipRol : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_TIP_EMP_ROL";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensaje, sEtiqueta;

            ListarTiposRoles(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ListarTiposEmpleados(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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

    public void ListarTiposRoles(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTiposRoles(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdTipoRol.DataSource = ds.Tables[0];
                grdTipoRol.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO TIPO ROL";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTADO TIPO ROL";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }

    public void ListarTiposEmpleados(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTipoEmpleado(out sError);
            if (sError.Length == 0)
            {
                grdTipoEmpleado.DataSource = ds.Tables[0];
                grdTipoEmpleado.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO TIPO DE EMPLEADOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTADO TIPO DE EMPLEADOS";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }

    public void ListadoEmplPorRol(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaEmplPorTipoRol(lblCodigoTipoRol.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[1].Rows[0][0].ToString() == "ok")
                {
                    grdTipoEmpPorRol.DataSource = ds.Tables[0];
                    grdTipoEmpPorRol.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA EMP. POR TIPO ROL";
                    sMensaje = ds.Tables[1].Rows[0][0].ToString();
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA EMP. POR TIPO ROL";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA EMP. POR TIPO ROL";
            sMensaje = "" + ex;
        }
    }

    public void GuardarDefinicionEmplPorRol(string sTipoRol, string sTipoEmpleado, string sSolicitud, out string sMensajeError, out string sMensajeOut, out string sEtiqueta)
    {
        string sPv_Error, sMensaje;

        sEtiqueta = "";
        sMensajeOut = "";
        sMensajeError = "";

        try
        {
            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarDefincionTipEmpPorRol(sTipoRol, sTipoEmpleado, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                              ((objUsario)Session["usuarios"]).SCodigoEmp, sSolicitud,
                                                                                              out sMensaje, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeOut = sMensaje;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR DEFINICION TIPO EMP. POR ROL";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR BD : GUARDAR DEFINICION TIPO EMP. POR ROL";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GUARDAR DEFINICION TIPO EMP. POR ROL";
            sMensajeError = "" + ex + "<br> ERROR : " + sError;
        }
    }

    public void Seleccionar(GridView grd, string schk, CheckBox chk, System.Drawing.Color c, out string Error2)
    {
        try
        {
            Error2 = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (chk.Checked)
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = true;
                    grd.Rows[i].BackColor = c;
                }
                else
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = false;
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
            Error2 = "Exception : SELECCIONAR TODAS LAS OPCIONES <br>" + ex;
            return;
        }
    }

    public void selectOpcion(GridView grd, string schk, System.Drawing.Color c, out string Error)
    {
        try
        {
            Error = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    grd.Rows[i].BackColor = c;

                }
                else
                {
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
            Error = "Exception : SELCCIONAR OPCIONES <br>" + ex;
            return;
        }
    }

    public void ValidaOpcionesSeleccionados(GridView grd, string schk, out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : VALIDAR OPCIONES<br>" + ex;
            return;
        }
    }

    protected void grdTipoRol_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeLista, sEtiquetaLista;
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdTipoRol.Rows.Count; i++)
                    grdTipoRol.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoRol.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoTipoRol.Text = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblTipoRolGRDTIPOROL")).Text;

                ListadoEmplPorRol(out sMensajeLista, out sEtiquetaLista);
                if (sMensajeLista.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetaLista, sMensajeLista, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetaLista);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                chkSeleccionarTodos.Checked = false;
                chkSeleccionaTodosEli.Checked = false;
            }
            catch (Exception ex)
            {
                


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPO DE ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TIPO DE ROL");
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

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdTipoEmpleado, "chkSelecciona", c, out Error);
        chkSeleccionarTodos.Checked = false;
        if (Error.Length != 0)
        {
            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES TIPO EMPLEADO", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES TIPO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    protected void chkSeleccionarTodos_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        Seleccionar(grdTipoEmpleado, "chkSelecciona", chkSeleccionarTodos, c, out Error2);
        if (Error2.Length != 0)
        {
            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES TIPO EMPLEADO", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES TIPO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSeleccionaTR_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.DarkRed;
        selectOpcion(grdTipoEmpPorRol, "chkSeleccionaTR", c, out Error);
        chkSeleccionaTodosEli.Checked = false;
        if (Error.Length != 0)
        {

         (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES TIPO EMPLEADO ELIMINA", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES TIPO EMPLEADO ELIMINA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSeleccionaTodosEli_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.DarkRed;
        Seleccionar(grdTipoEmpPorRol, "chkSeleccionaTR", chkSeleccionaTodosEli, c, out Error2);
        if (Error2.Length != 0)
        {
            


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR TODO TIPO EMPLEADO ELIMINA", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR TODO TIPO EMPLEADO ELIMINA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sMensaje, sEtiqueta;
        string sMensajeLista, sEtiquetaLista, val, Error1;
        if (lblCodigoTipoRol.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un ROL...");
            return;
        }

        ValidaOpcionesSeleccionados(grdTipoEmpleado, "chkSelecciona", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val != "1")
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun tipo de Empleado...");
                return;
            }
        }
        else
        {
      

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONA TIPO EMPLEADO", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONA TIPO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        for (int i = 0; i < grdTipoEmpleado.Rows.Count; i++)
        {
            if (((CheckBox)grdTipoEmpleado.Rows[i].FindControl("chkSelecciona")).Checked == true)
            {
                GuardarDefinicionEmplPorRol(lblCodigoTipoRol.Text,
                                            ((Label)grdTipoEmpleado.Rows[i].FindControl("lblTipoEmpleasoGRDTIPOEMP")).Text, "GRABAR",
                                             out sMensajeError, out sMensaje, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblMensaje.Text = sMensaje;
                }
                else
                {
                    lblMensajeError.Text = lblMensajeError.Text + "<br>" + sMensajeError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", lblMensajeError.Text + " " + sMensajeError, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                }
            }
        }

        ListadoEmplPorRol(out sMensajeLista, out sEtiquetaLista);
        if (sMensajeLista.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetaLista, sMensajeLista, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetaLista);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        if (lblMensajeError.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage(lblMensaje.Text);
        }
        else
        {
            OKMessageBox1.ShowMessage(lblMensajeError.Text);
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sMensaje, sEtiqueta;
        string sMensajeLista, sEtiquetaLista, val, Error1;

        ValidaOpcionesSeleccionados(grdTipoEmpPorRol, "chkSeleccionaTR", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val != "1")
            {
                OKMessageBox1.ShowMessage("No se ha selccionado ningun Registro para la Eliminación...");
                return;
            }
        }
        else
        {
          

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONA TIPO EMPLEADO", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONA TIPO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        for (int i = 0; i < grdTipoEmpPorRol.Rows.Count; i++)
        {
            if (((CheckBox)grdTipoEmpPorRol.Rows[i].FindControl("chkSeleccionaTR")).Checked == true)
            {
                GuardarDefinicionEmplPorRol(((Label)grdTipoEmpPorRol.Rows[i].FindControl("lblTipoRolGRDTIPOEMPPORROL")).Text,
                                            ((Label)grdTipoEmpPorRol.Rows[i].FindControl("lblTipoEmpleadoGRDTIPOEMPPORROL")).Text, "ELIMINAR",
                                             out sMensajeError, out sMensaje, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblMensaje.Text = sMensaje;
                }
                else
                {
                    lblMensajeError.Text = lblMensajeError.Text + "<br>" + sMensajeError;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", lblMensajeError.Text + " " + sMensajeError, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                   
                }
            }
        }

        ListadoEmplPorRol(out sMensajeLista, out sEtiquetaLista);
        if (sMensajeLista.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetaLista, sMensajeLista, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetaLista);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        if (lblMensajeError.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage(lblMensaje.Text);
        }
        else
        {
            OKMessageBox1.ShowMessage(lblMensajeError.Text);
        }
    }
}