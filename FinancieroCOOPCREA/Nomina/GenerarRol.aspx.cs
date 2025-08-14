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

public partial class Nomina_GenerarRol : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_GEN_ROL_PAGO";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SIButtonPresssed);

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

    public void ListadoRolEmpl(string rol)
    {

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTiposRolEmp(rol, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                grdTipoEmpleado.DataSource = ds.Tables[0];
                grdTipoEmpleado.DataBind();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR ROL EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR ROL EMPLEADO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR ROL EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR ROL EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdTipoRol_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.ToString().Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdTipoRol.Rows.Count; i++)
                    grdTipoRol.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoRol.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string tipoRol = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblTipoRolGRDTIPOROL")).Text;

                txtFechaRol.Text = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblFechaRolGeneraGRDTIPOROL")).Text;
                lblDias.Text = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblDiasGRDTIPOROL")).Text;

                /*DateTime sFechaVencimiento;
                int NumDiasPlazo = int.Parse(lblDias.Text);
                string sFechaReg = Convert.ToDateTime(txtFechaRol.Text).ToString("dd/MM/yyyy");
                sFechaVencimiento = Convert.ToDateTime(sFechaReg).AddDays(+NumDiasPlazo);

                txtFechaRol.Text = Convert.ToDateTime(sFechaVencimiento).ToString("dd/MM/yyyy");*/

                lblTipoRol.Text = tipoRol;

                ListadoRolEmpl(tipoRol);


                grdRubros.DataSource = null;
                grdRubros.DataBind();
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

    public void ListadoRubrosXRol(string rol)
    {

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarRubrosXTipoRol(rol, out sError);

            if (sError.Length == 0)
            {
                grdRubros.DataSource = ds.Tables[0];
                grdRubros.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR RUBROS POR ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR RUBROS POR ROL");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR RUBROS POR ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR RUBROS POR ROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void VerificaCarga(out string svalidaExiste, out string sMensajeError, out string sEtiqueta)
    {
        string sExiste, sPv_Error;
        svalidaExiste = "";
        sMensajeError = "";
        sEtiqueta = "";
        try
        {
            string ds = (new clsNomina(((objGeneral)Session["servidor"]))).VerificaCargaPrestamoCarga(lblTipoRol.Text, lblCodTipoEmpl.Text, txtFechaRol.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                      out sExiste, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    svalidaExiste = sExiste;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : VALIDA CARGA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDA CARGA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : VALIDA CARGA";
            sMensajeError = "" + ex + "<br>ERROR : " + sError;
        }
    }

    void CargaPrestamos()
    {
        string sMensaje, PV_Error;
        try
        {
            if (lblTipoRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha Selecciona ningun Rol...");
                return;
            }

            if (lblCodTipoEmpl.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar un Tipo de Empleado...");
                return;
            }

            if (txtFechaRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la Fecha para Generar el Rol...");
                return;
            }

            if ((new clsNomina((objGeneral)Session["servidor"])).CargarPrestamosEmpleado(lblTipoRol.Text, lblCodTipoEmpl.Text, txtFechaRol.Text,
                                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        out sMensaje, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    //OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {
                    //OKMessageBox1.ShowMessage(PV_Error, "MENSAJE BD : CARGAR PRESTAMOS EMPLEADOS");
                }
            }
            else
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PRESTAMOS EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PRESTAMOS EMPLEADOS");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PRESTAMOS EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PRESTAMOS EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void  omb_SIButtonPresssed(object sender, EventArgs e)
    {
        CargaPrestamos();
    }
    protected void grdTipoEmpleado_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.ToString().Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdTipoEmpleado.Rows.Count; i++)
                    grdTipoEmpleado.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoEmpleado.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodTipoEmpl.Text = ((Label)grdTipoEmpleado.Rows[rowNum].FindControl("lblTipoEmpleasoGRDTIPOEMP")).Text;

                ListadoRubrosXRol(lblTipoRol.Text);
            }
            catch (Exception ex)
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPO DE EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TIPO DE EMPLEADO");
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

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        string sMensaje, PV_Error;
        try
        {
            if (lblTipoRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha Selecciona ningun Rol...");
                return;
            }

            if (lblCodTipoEmpl.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar un Tipo de Empleado...");
                return;
            }

            if (txtFechaRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la Fecha para Generar el Rol...");
                return;
            }

            if ((new clsNomina((objGeneral)Session["servidor"])).GenerarRol(lblTipoRol.Text, lblCodTipoEmpl.Text, txtFechaRol.Text,
                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            out sMensaje, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {
                  

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ROL", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ROL");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void btnCargarPrestamosEmpleado_Click(object sender, EventArgs e)
    {
        string sValida, sMensajeError, sEtiqueta;

        VerificaCarga(out sValida, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {

            if (Convert.ToDecimal(sValida) > 0)
                SINOMessageBox1.ShowMessage("Ya existe cargado los prestamos a Empleados.<br>¿Desea volver a cargarlos?");
            else
                CargaPrestamos();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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