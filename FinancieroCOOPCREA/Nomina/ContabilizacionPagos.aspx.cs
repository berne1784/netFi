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

public partial class ObligacionesFinancieras_ContabilizacionPagos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_CONT_PAGOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        //SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SIButtonPresssed);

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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR ROL POR EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR ROL POR EMPLEADO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR ROL POR EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR ROL POR EMPLEADO");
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
        var objUser = (objUsario)Session["usuarios"];
        string PV_Error;

        if (lblTipoRol.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del tipo de rol...");
        }

        if (lblTipoRol.Text == "1")
        {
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
                    OKMessageBox1.ShowMessage("No existe la Fecha para Generar Contabilización...");
                    return;
                }

                if ((new clsNomina((objGeneral)Session["servidor"])).ContabilizarRol(objUser.SCodigoEmp, txtFechaRol.Text, lblTipoRol.Text, objUser.SCodigoUser, out PV_Error, out sError))
                {
                    if (PV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Proceso realizado exitosamente...");
                    }
                    else
                    {
                    
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR CONTABILIZACIÓN", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR CONTABILIZACIÓN");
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
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR CONTABILIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR CONTABILIZACIÓN");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR CONTABILIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR CONTABILIZACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        //---ROL PROVISIÓN--
        if (lblTipoRol.Text == "2")
        {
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
                    OKMessageBox1.ShowMessage("No existe la Fecha para Generar Contabilización...");
                    return;
                }

                if ((new clsNomina((objGeneral)Session["servidor"])).ContabilizarRolProvision(objUser.SCodigoEmp, txtFechaRol.Text, lblTipoRol.Text, objUser.SCodigoUser, out PV_Error, out sError))
                {
                    if (PV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Proceso realizado exitosamente...");
                    }
                    else
                    {
                     
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GENERAR CONTABILIZACIÓN PROVISIÓN", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GENERAR CONTABILIZACIÓN PROVISIÓN");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GENERAR CONTABILIZACIÓN PROVISIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GENERAR CONTABILIZACIÓN PROVISIÓN");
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
         
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GENERAR CONTABILIZACIÓN PROVISIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GENERAR CONTABILIZACIÓN PROVISIÓN");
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
}