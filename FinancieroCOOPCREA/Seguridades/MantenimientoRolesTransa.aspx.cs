using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosSeguridades;
using CapaDeValidacion;

public partial class Seguridades_MantenimientoRolesTransa : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "K15_ASIG_TRANSA_ROL";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        if (!IsPostBack)
        {
            ListarRoles();
            ListMoneda();

            chkSelecTodoTransa.Visible = false;
            chkSelectTodoTransaEli.Visible = false;
            chkSelecTodoOtrTransa.Visible = false;
            chkSelecTodoOtrElimina.Visible = false;

            lblCodigoOpcion.Text = "K9_B10";
            lblDescripcionOpcion.Text = "Asignación de Transacciones a Roles";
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
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE_BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    void ListarRoles()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListaROLES(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRoles.DataSource = dt.Tables[0];
                    grdRoles.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR ROLES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR ROLES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR ROLES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR ROLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListMoneda()
    {
        string sPv_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarMonedas(out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdMoneda.DataSource = dt.Tables[0];
                    grdMoneda.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR MONEDA");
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
                OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE_BD : CARGAR MONEDA");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListProductos()
    {
        string sPv_Error;
        try
        {
            if (lblCodMoneda.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarProductos(lblCodMoneda.Text, out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdProductos.DataSource = dt.Tables[0];
                    grdProductos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PRODUCTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PRODUCTOS");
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
                OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE_BD : CARGAR PRODUCTOS");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListTransa()
    {
        try
        {
            if (lblCodMoneda.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }
            if (lblCodProducto.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar un **Producto**...");
                return;
            }
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarTrancciones(lblCodMoneda.Text, "1", lblCodProducto.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdTransacciones.DataSource = dt.Tables[0];
                    grdTransacciones.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListOtrasTransacc()
    {
        try
        {
            if (lblCodMoneda.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarOtrasTranacc(lblCodMoneda.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrasTransacciones.DataSource = dt.Tables[0];
                    grdOtrasTransacciones.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR OTRAS TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR OTRAS TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR OTRAS TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR OTRAS TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR OTRAS TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR OTRAS TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListConceptosTransa()
    {
        try
        {
            if (lblCodRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar un **Rol**...");
                return;
            }
            if (lblCodMoneda.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }

            if (lblCodProducto.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar un **Producto**...");
                return;
            }
            if (lblCodTransa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar una **Transacción**...");
                return;
            }
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListaConceptosTransa(lblCodMoneda.Text, "1", lblCodProducto.Text,
                                                                                                  lblCodTransa.Text, lblCodRol.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdConceptos.DataSource = dt.Tables[0];
                    grdConceptos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR CONCEPTOS TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR CONCEPTOS TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR CONCEPTOS TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR CONCEPTOS TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CONCEPTOS TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CONCEPTOS TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListConceptosOTRTransa()
    {
        try
        {
            if (lblCodRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar un **Rol**...");
                return;
            }
            if (lblCodMoneda.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }

            if (lblCodOtrTransa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar una **Transacción**...");
                return;
            }
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListaConceptosOTRTransa(lblCodMoneda.Text, lblCodOtrTransa.Text, lblCodRol.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrasTransaConceptos.DataSource = dt.Tables[0];
                    grdOtrasTransaConceptos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR CONCEPTOS OTR. TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR CONCEPTOS OTR. TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR CONCEPTOS OTR. TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR CONCEPTOS OTR. TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CONCEPTOS OTR. TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CONCEPTOS OTR. TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListTransaAsigRol()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListaRolTransaAsig(lblCodRol.Text, lblCodMoneda.Text, "1", lblCodProducto.Text, lblCodTransa.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdTransaAsignadas.DataSource = dt.Tables[0];
                    grdTransaAsignadas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TRANSACCIONES ASIGNADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TRANSACCIONES ASIGNADAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR TRANSACCIONES ASIGNADAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR TRANSACCIONES ASIGNADAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TRANSACCIONES ASIGNADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TRANSACCIONES ASIGNADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListOTRTransaAsigRol()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListaRolotrTransaAsig(lblCodRol.Text, lblCodMoneda.Text, lblCodOtrTransa.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrTrasnsaAsignadas.DataSource = dt.Tables[0];
                    grdOtrTrasnsaAsignadas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR OTR. TRANSACCIONES ASIGNADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR OTR. TRANSACCIONES ASIGNADAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR OTR. TRANSACCIONES ASIGNADAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR OTR. TRANSACCIONES ASIGNADAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR OTR. TRANSACCIONES ASIGNADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR OTR. TRANSACCIONES ASIGNADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void GrabarRolTransa(out string sMensaje, out string MensajeError)
    {
        try
        {
            string Mensaje = "";
            sMensaje = "";
            MensajeError = "";
            for (int i = 0; i < grdConceptos.Rows.Count; i++)
            {
                if (((CheckBox)grdConceptos.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarRolTransacciones(lblAccionTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                   lblCodMoneda.Text, lblCodProducto.Text, "1", lblCodTransa.Text,
                                                                                                   ((Label)grdConceptos.Rows[i].FindControl("lblCodConceptoGRDCON")).Text, "1",
                                                                                                   lblCodRol.Text, out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE_BD :  GUARDAR ROL TRANSACCIONES <br>" + sPVError + "<br>" +
                                            "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                            "Código Concepto: " + ((Label)grdConceptos.Rows[i].FindControl("lblCodConceptoGRDCON")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : GUARDAR ROL TRANSACCIONES <br>" + sPVError + "<br>" +
                                        "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                        "Código Concepto: " + ((Label)grdConceptos.Rows[i].FindControl("lblCodConceptoGRDCON")).Text;
                        return;
                    }
                }
            }

            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : GUARDAR ROL TRANSACCIONES <br> " + ex;
            return;
        }
    }

    public void EliminaRolTransa(out string sMensaje, out string MensajeError)
    {
        try
        {
            string Mensaje = "";
            sMensaje = "";
            MensajeError = "";
            for (int i = 0; i < grdTransaAsignadas.Rows.Count; i++)
            {
                if (((CheckBox)grdTransaAsignadas.Rows[i].FindControl("chkSeleccionaASIG")).Checked)
                {
                    if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarRolTransacciones(lblAccionTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                   ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodEmpGRDROLTRANASIG")).Text,
                                                                                                   ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodMonGRDROLTRANASIG")).Text,
                                                                                                   ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodProdGRDROLTRANASIG")).Text,
                                                                                                   ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodActFinanGRDROLTRANASIG")).Text,
                                                                                                   ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodTransaGRDROLTRANASIG")).Text,
                                                                                                   ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodConceptoGRDROLTRANASIG")).Text,
                                                                                                   ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodTipCliGRDROLTRANASIG")).Text,
                                                                                                   ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodRolGRDROLTRANASIG")).Text,
                                                                                                   out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE_BD :  ELIMINA ROL TRANSACCIONES <br>" + sPVError + "<br>" +
                                            "Código Prod.: " + ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodProdGRDROLTRANASIG")).Text + "<br>" +
                                            "Código Concepto: " + ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodConceptoGRDROLTRANASIG")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : ELIMINA ROL TRANSACCIONES <br>" + sPVError + "<br>" +
                                        "Código Prod.: " + ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodProdGRDROLTRANASIG")).Text + "<br>" +
                                        "Código Concepto: " + ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodConceptoGRDROLTRANASIG")).Text;
                        return;
                    }
                }
            }

            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : ELIMINA ROL TRANSACCIONES <br> " + ex;
            return;
        }
    }

    public void GrabarRolOTRTransa(out string sMensaje, out string MensajeError)
    {
        try
        {
            string Mensaje = "";
            sMensaje = "";
            MensajeError = "";
            for (int i = 0; i < grdOtrasTransaConceptos.Rows.Count; i++)
            {
                if (((CheckBox)grdOtrasTransaConceptos.Rows[i].FindControl("chkSeleccionaOTR")).Checked)
                {
                    if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarRolTransacciones(lblAccionOtrTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                   lblCodMoneda.Text, "0", "0", lblCodOtrTransa.Text,
                                                                                                   ((Label)grdOtrasTransaConceptos.Rows[i].FindControl("lblCodOtrTransacConceptoGRD")).Text, "1",
                                                                                                   lblCodRol.Text, out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE_BD :  GUARDAR ROL OTR. TRANSACCIONES <br>" + sPVError + "<br>" +
                                            "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                            "Código Concepto: " + ((Label)grdOtrasTransaConceptos.Rows[i].FindControl("lblCodOtrTransacConceptoGRD")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : GUARDAR ROL OTR. TRANSACCIONES <br>" + sPVError + "<br>" +
                                        "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                        "Código Concepto: " + ((Label)grdOtrasTransaConceptos.Rows[i].FindControl("lblCodOtrTransacConceptoGRD")).Text;
                        return;
                    }
                }
            }

            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : GUARDAR ROL OTR. TRANSACCIONES <br> " + ex;
            return;
        }
    }

    public void EliminaRolOTRTransa(out string sMensaje, out string MensajeError)
    {
        try
        {
            string Mensaje = "";
            sMensaje = "";
            MensajeError = "";
            for (int i = 0; i < grdOtrTrasnsaAsignadas.Rows.Count; i++)
            {
                if (((CheckBox)grdOtrTrasnsaAsignadas.Rows[i].FindControl("chkSeleccionaOTRASIG")).Checked)
                {
                    if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarRolTransacciones(lblAccionOtrTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                   ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodEmpGRDROLOTRTRANASIG")).Text,
                                                                                                   ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodMonGRDROLOTRTRANASIG")).Text,
                                                                                                   ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodProdGRDROLOTRTRANASIG")).Text,
                                                                                                   ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodActFinanGRDROLOTRTRANASIG")).Text,
                                                                                                   ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodTransaGRDROLOTRTRANASIG")).Text,
                                                                                                   ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodConceptoGRDROLOTRTRANASIG")).Text,
                                                                                                   ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodTipCliGRDROLOTRTRANASIG")).Text,
                                                                                                   ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodRolGRDROLOTRTRANASIG")).Text,
                                                                                                   out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE_BD :  ELIMINA ROL OTR. TRANSACCIONES <br>" + sPVError + "<br>" +
                                            "Código Prod.: " + ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodProdGRDROLTRANASIG")).Text + "<br>" +
                                            "Código Concepto: " + ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodConceptoGRDROLTRANASIG")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : ELIMINA ROL OTR. TRANSACCIONES <br>" + sPVError + "<br>" +
                                        "Código Prod.: " + ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodProdGRDROLTRANASIG")).Text + "<br>" +
                                        "Código Concepto: " + ((Label)grdOtrTrasnsaAsignadas.Rows[i].FindControl("lblCodConceptoGRDROLTRANASIG")).Text;
                        return;
                    }
                }
            }

            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : ELIMINA ROL OTR. TRANSACCIONES <br> " + ex;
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

    void GrdNUllROl()
    {
        grdProductos.DataSource = null;
        grdProductos.DataBind();
        grdProductos.Visible = false;

        grdTransacciones.DataSource = null;
        grdTransacciones.DataBind();
        grdTransacciones.Visible = false;

        grdConceptos.DataSource = null;
        grdConceptos.DataBind();
        grdConceptos.Visible = false;

        grdTransaAsignadas.DataSource = null;
        grdTransaAsignadas.DataBind();
        grdTransaAsignadas.Visible = false;

        grdOtrasTransacciones.DataSource = null;
        grdOtrasTransacciones.DataBind();
        grdOtrasTransacciones.Visible = false;

        grdOtrasTransaConceptos.DataSource = null;
        grdOtrasTransaConceptos.DataBind();
        grdOtrasTransaConceptos.Visible = false;

        grdOtrTrasnsaAsignadas.DataSource = null;
        grdOtrTrasnsaAsignadas.DataBind();
        grdOtrTrasnsaAsignadas.Visible = false;

        lblCodMoneda.Text = null;
        lblCodProducto.Text = null;
        lblCodTransa.Text = null;
        lblCodOtrTransa.Text = null;
        lblAccionTransa.Text = null;
        lblAccionOtrTransa.Text = null;

        chkSelecTodoTransa.Visible = false;
        chkSelectTodoTransaEli.Visible = false;
        chkSelecTodoOtrTransa.Visible = false;
        chkSelecTodoOtrElimina.Visible = false;
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string val, Error1, Error2, Mensaje;
        lblAccionTransa.Text = "ELIMINAR";
        ValidaOpcionesSeleccionados(grdTransaAsignadas, "chkSeleccionaASIG", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                EliminaRolTransa(out Mensaje, out Error2);
                if (Error2.Length == 0)
                {
                    Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_TRANSA_ROL");
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListConceptosTransa();
                    ListTransaAsigRol();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR_TRANSA_ROL", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR_TRANSA_ROL");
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
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna Transacción para la Eliminación...", "TRANSACCIONES");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string val, Error1, Error2, Mensaje;
        lblAccionOtrTransa.Text = "ELIMINAR";
        ValidaOpcionesSeleccionados(grdOtrTrasnsaAsignadas, "chkSeleccionaOTRASIG", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                EliminaRolOTRTransa(out Mensaje, out Error2);
                if (Error2.Length == 0)
                {
                    Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_OTRAS_TRANSA_ROL");
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListConceptosOTRTransa();
                    ListOTRTransaAsigRol();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR_OTRAS_TRANSA_ROL", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR_OTRAS_TRANSA_ROL");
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
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna Transacción para la Eliminación...", "OTRAS TRANSACCIONES");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ValidaOpcionesSeleccionados", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ValidaOpcionesSeleccionados");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdConceptos, "chkSelecciona", c, out Error);
        chkSelecTodoTransa.Checked = false;
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR OPCIONES CONCEPTOS");
        }
    }
    protected void chkSeleccionaASIG_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        selectOpcion(grdTransaAsignadas, "chkSeleccionaASIG", c, out Error);
        chkSelectTodoTransaEli.Checked = false;
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR OPCIONES ASIG. CONCEPTOS");
        }
    }
    protected void chkSeleccionaOTR_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdOtrasTransaConceptos, "chkSeleccionaOTR", c, out Error);
        chkSelecTodoOtrTransa.Checked = false;
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR OPCIONES OTR. CONCEPTOS");
        }
    }
    protected void chkSeleccionaOTRASIG_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        selectOpcion(grdOtrTrasnsaAsignadas, "chkSeleccionaOTRASIG", c, out Error);
        chkSelecTodoOtrElimina.Checked = false;
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR OPCIONES OTR. ASIG. CONCEPTOS");
        }
    }
    protected void grdRoles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodRol.Text = ((Label)grdRoles.SelectedRow.FindControl("lblCodROLGRD")).Text;
            GrdNUllROl();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ROLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (lblCodRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar un **ROL**");
                return;
            }
            lblCodMoneda.Text = ((Label)grdMoneda.SelectedRow.FindControl("lblCodMonedaGRD")).Text;
            ListProductos();
            ListOtrasTransacc();
            grdProductos.Visible = true;
            grdOtrasTransacciones.Visible = true;

            grdTransacciones.DataSource = null;
            grdTransacciones.DataBind();
            grdTransacciones.Visible = false;

            grdConceptos.DataSource = null;
            grdConceptos.DataBind();
            grdConceptos.Visible = false;

            grdTransaAsignadas.DataSource = null;
            grdTransaAsignadas.DataBind();
            grdTransaAsignadas.Visible = false;

            grdOtrasTransaConceptos.DataSource = null;
            grdOtrasTransaConceptos.DataBind();
            grdOtrasTransaConceptos.Visible = false;

            grdOtrTrasnsaAsignadas.DataSource = null;
            grdOtrTrasnsaAsignadas.DataBind();
            grdOtrTrasnsaAsignadas.Visible = false;

            chkSelecTodoTransa.Visible = false;
            chkSelectTodoTransaEli.Visible = false;
            chkSelecTodoOtrTransa.Visible = false;
            chkSelecTodoOtrElimina.Visible = false;

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodProducto.Text = ((Label)grdProductos.SelectedRow.FindControl("lblCodProGRD")).Text;
            ListTransa();
            grdTransacciones.Visible = true;

            grdConceptos.Visible = false;
            grdTransaAsignadas.Visible = false;

            grdConceptos.DataSource = null;
            grdConceptos.DataBind();

            grdTransaAsignadas.DataSource = null;
            grdTransaAsignadas.DataBind();

            chkSelecTodoTransa.Visible = false;
            chkSelectTodoTransaEli.Visible = false;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodTransa.Text = ((Label)grdTransacciones.SelectedRow.FindControl("lblCodTransaGRD")).Text;
            ListConceptosTransa();
            ListTransaAsigRol();
            grdConceptos.Visible = true;
            grdTransaAsignadas.Visible = true;

            lblAccionTransa.Text = null;

            chkSelecTodoTransa.Visible = true;
            chkSelectTodoTransaEli.Visible = true;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdOtrasTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodOtrTransa.Text = ((Label)grdOtrasTransacciones.SelectedRow.FindControl("lblCodOtrTransaGRD")).Text;
            ListConceptosOTRTransa();
            ListOTRTransaAsigRol();

            grdOtrasTransaConceptos.Visible = true;
            grdOtrTrasnsaAsignadas.Visible = true;

            chkSelecTodoOtrTransa.Visible = true;
            chkSelecTodoOtrElimina.Visible = true;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OTRAS TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OTRAS TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkSelecTodoTransa_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        Seleccionar(grdConceptos, "chkSelecciona", chkSelecTodoTransa, c, out Error2);
        if (Error2.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES ASIGNAR.", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES ASIGNAR.");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkSelectTodoTransaEli_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        Seleccionar(grdTransaAsignadas, "chkSeleccionaASIG", chkSelectTodoTransaEli, c, out Error2);
        if (Error2.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES ELIMINAR TRANSA.", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES ELIMINAR TRANSA.");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkSelecTodoOtrTransa_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        Seleccionar(grdOtrasTransaConceptos, "chkSeleccionaOTR", chkSelecTodoOtrTransa, c, out Error2);
        if (Error2.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES OTR. TRANSA. ASIGNA", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES OTR. TRANSA. ASIGNA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkSelecTodoOtrElimina_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        Seleccionar(grdOtrTrasnsaAsignadas, "chkSeleccionaOTRASIG", chkSelecTodoOtrElimina, c, out Error2);
        if (Error2.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES OTR. TRANSA. ELIMINA", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES OTR. TRANSA. ELIMINA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ImgBtnAgregarTransaciones_Click(object sender, ImageClickEventArgs e)
    {
        lblAccionTransa.Text = null;
        string val, Error1, Error2, Mensaje;
        if (lblCodRol.Text.Length != 0)
        {
            if (lblCodMoneda.Text.Length != 0)
            {
                if (lblCodTransa.Text.Length != 0)
                {
                    ValidaOpcionesSeleccionados(grdConceptos, "chkSelecciona", out val, out Error1);
                    if (Error1.Length == 0)
                    {
                        if (val == "1")
                        {
                            lblAccionTransa.Text = "GRABAR";
                            GrabarRolTransa(out Mensaje, out Error2);
                            if (Error2.Length == 0)
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "AGREGAR_TRANSA_ROL");
                                OKMessageBox1.ShowMessage(Mensaje, "TRANSACCIONES");
                                ListConceptosTransa();
                                ListTransaAsigRol();
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TRANSACCIONES", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TRANSACCIONES");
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
                            OKMessageBox1.ShowMessage("No se ha selccionado ningun Concepto...", "TRANSACCIONES");
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TRANSACCIONES", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TRANSACCIONES");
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
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar una **TRANSACCIÓN**", "TRANSACCIONES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **MONEDA**", "TRANSACCIONES");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Selccionar un **ROL**", "TRANSACCIONES");
        }
    }
    protected void ImgBtnEliminaTransaAsig_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de Eliminar las transacciones Seleccionadas?", "TRANSACCIONES");
    }
    protected void ImgBtnAgregaOtrTransa_Click(object sender, ImageClickEventArgs e)
    {
        lblAccionOtrTransa.Text = null;
        string val, Error1, Error2, Mensaje;
        if (lblCodRol.Text.Length != 0)
        {
            if (lblCodMoneda.Text.Length != 0)
            {
                if (lblCodOtrTransa.Text.Length != 0)
                {
                    ValidaOpcionesSeleccionados(grdOtrasTransaConceptos, "chkSeleccionaOTR", out val, out Error1);
                    if (Error1.Length == 0)
                    {
                        if (val == "1")
                        {
                            lblAccionOtrTransa.Text = "GRABAR";
                            GrabarRolOTRTransa(out Mensaje, out Error2);
                            if (Error2.Length == 0)
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "AGREGAR_OTRAS_TRANSA_ROL");
                                OKMessageBox1.ShowMessage(Mensaje, "OTRAS TRANSACCIONES");
                                ListConceptosOTRTransa();
                                ListOTRTransaAsigRol();
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OTRAS TRANSACCIONES", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OTRAS TRANSACCIONES");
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
                            OKMessageBox1.ShowMessage("No se ha selccionado ningun Concepto...", "OTRAS TRANSACCIONES");
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ValidaOpcionesSeleccionados", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ValidaOpcionesSeleccionados");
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
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar una **TRANSACCIÓN**", "OTRAS TRANSACCIONES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar la **MONEDA**", "OTRAS TRANSACCIONES");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Selccionar un **ROL**", "OTRAS TRANSACCIONES");
        }
    }
    protected void ImgBtnOtrTransaElimina_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta seguro de Eliminar las transacciones Seleccionadas?", "OTRAS TRANSACCIONES");
    }
}