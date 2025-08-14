using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosSRP;
using CapaDatosDAL;
using CapaDeDatosSeguridades;
using CapaDeValidacion;

public partial class ActivosFijos_MantenimientoCargos : System.Web.UI.Page
{
    string sError, sPVError, sMensajeError, sEtiqueta, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SRP3_ASIG_CUEN_IP";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (!IsPostBack)
        {
            TabContainer2.ActiveTabIndex = 0;

            ListaMonedas(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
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

            ListarProductos(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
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

            ListarTransacciones(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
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

            ListarIp(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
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

            ListOtrasTransacc(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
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

            /*ListConceptosOTRTransa(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }*/
        }
    }


    void limpiarCampos()
    {
        txtNumCuenta.Text = null;
        txtCtaBce.Text = null;
        txtCtaIp.Text = null;
        txtApBCE.Text = null;
        txtCodConceptoIngreso.Text = null;
        txtDescConIn.Text = null;
    }

    public void ListaMonedas(out string MensajeError, out string Etiqueta)
    {
        MensajeError = "";
        Etiqueta = "";
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosMoneda(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlMoneda.DataSource = dt.Tables[0];
                ddlMoneda.DataTextField = "descripcion_moneda";
                ddlMoneda.DataValueField = "codigo_moneda";
                ddlMoneda.DataBind();
                ddlMoneda_SelectedIndexChanged(null, null);
                txtMoneda.Text = ddlMoneda.SelectedValue;
            }
            else
            {
                Etiqueta = "ERROR : LISTAR MONEDA";
                MensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            Etiqueta = "Exception : LISTAR MONEDA";
            MensajeError = "" + ex;
            return;
        }
    }

    public void ListarProductos(out string MensajeError, out string Etiqueta)
    {
        MensajeError = "";
        Etiqueta = "";
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario obUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsSRP(objGen)).ListarProductos(txtMoneda.Text, out sPVError, out sError);

            if (sPVError.Trim().Length == 0)
            {
                if (sError.Trim().Length == 0)
                {

                    ddlCodProdIn.DataTextField = "DESCRIPCION";
                    ddlCodProdIn.DataValueField = "CODIGO_PRODUCTO";
                    ddlCodProdIn.DataSource = dt.Tables[0];
                    ddlCodProdIn.DataBind();

                    ddlCodProdIn_SelectedIndexChanged(null, null);

                    txtCodProdIn.Text = ddlCodProdIn.SelectedValue;
                }
                else
                {
                    Etiqueta = "ERROR : LISTAR PRODUCTOS";
                    MensajeError = sError;
                    return;
                }
            }
            else
            {
                Etiqueta = "MENSAJE_BD : LISTAR PRODUCTOS";
                MensajeError = sPVError;
                return;
            }
        }
        catch (Exception ex)
        {
            Etiqueta = "Exception : LISTAR PRODUCTOS";
            MensajeError = "" + ex;
            return;
        }
    }

    public void ListarTransacciones(out string MensajeError, out string Etiqueta)
    {
        MensajeError = "";
        Etiqueta = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario obUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_TRANSACCIONES(obUse.SCodigoEmp,ddlMoneda.SelectedValue,txtCodProdIn.Text, out sError);
            if (sError.Trim().Length == 0)
            {
                ddlTransaIn.DataSource = dt.Tables[0];
                ddlTransaEg.DataSource = dt.Tables[0];
                ddlTransaReverso.DataSource = dt.Tables[0];
                ddlTransaRevComi.DataSource = dt.Tables[0];

                ddlTransaIn.DataTextField = "descripcion";
                ddlTransaEg.DataTextField = "descripcion";
                ddlTransaReverso.DataTextField = "descripcion";
                ddlTransaRevComi.DataTextField = "descripcion";

                ddlTransaIn.DataValueField = "codigo_transaccion";
                ddlTransaEg.DataValueField = "codigo_transaccion";
                ddlTransaReverso.DataValueField = "codigo_transaccion";
                ddlTransaRevComi.DataValueField = "codigo_transaccion";

                ddlTransaIn.DataBind();
                ddlTransaEg.DataBind();
                ddlTransaReverso.DataBind();
                ddlTransaRevComi.DataBind();

                ddlTransaIn_SelectedIndexChanged(null, null);
                ddlTransaEg_SelectedIndexChanged(null, null);
                ddlTransaReverso_SelectedIndexChanged(null, null);
                ddlTransaRevComi_SelectedIndexChanged(null, null);
            }
            else
            {
                Etiqueta = "ERROR : LISTAR TRANSACCIONES";
                MensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            Etiqueta = "Exception : LISTAR TRANSACCIONES";
            MensajeError = "" + ex;
            return;
        }
    }

    public void ListarIp(out string MensajeError, out string Etiqueta)
    {
        MensajeError = "";
        Etiqueta = "";
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt = (new clsSRP(objGen)).ListarIp(out sError);
            if (sError.Length == 0)
            {
                grdInstituciones.DataSource = dt.Tables[0];
                grdInstituciones.DataBind();
            }
            else
            {
                Etiqueta = "ERROR : LISTAR INSTITUCIONES PÚBLICAS";
                MensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            Etiqueta = "Exception : LISTAR INSTITUCIONES PÚBLICAS";
            MensajeError = "" + ex;
            return;
        }
    }

    public void ListOtrasTransacc(out string MensajeError, out string Etiqueta)
    {
        try
        {
            MensajeError = "";
            Etiqueta = "";

            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarOtrasTranacc(ddlMoneda.SelectedValue, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    ddlOtTransa.DataValueField = "CODIGO_OT_TRANSACCION";
                    ddlOtTransa.DataTextField = "DESCRIPCION";

                    ddlOtTransa.DataSource = dt.Tables[0];
                    ddlOtTransa.DataBind();

                    ddlOtTransa_SelectedIndexChanged(null, null);
                }
                else
                {
                    Etiqueta = "ERROR : CARGAR OTRAS TRANSACCIONES";
                    MensajeError = sError;
                }
            }
            else
            {
                Etiqueta = "MENSAJE_BD : CARGAR OTRAS TRANSACCIONES";
                MensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            Etiqueta="Exception : LISTAR OTRAS TRANSACCIONES";
            MensajeError = "" + ex;
        }
    }

    public void ListConceptosOTRTransa(out string MensajeError, out string Etiqueta)
    {
        try
        {
            MensajeError = "";
            Etiqueta = "";
            DataSet dt = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaConceptosOT(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue,txtCodOtTransa.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    ddlOtConcepto.DataValueField = "CODIGO_CONCEPTO_OT";
                    ddlOtConcepto.DataTextField = "DESCRIPCION";

                    ddlOtConcepto.DataSource = dt.Tables[0];
                    ddlOtConcepto.DataBind();

                    ddlOtConcepto_SelectedIndexChanged(null, null);
                }
                else
                {
                    Etiqueta = "ERROR : CARGAR CONCEPTOS OTR. TRANSACCIONES";
                   MensajeError = sError;
                }
            }
            else
            {
                Etiqueta = "MENSAJE_BD : CARGAR CONCEPTOS OTR. TRANSACCIONES";
                MensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            Etiqueta = "Exception : LISTAR CONCEPTOS OTR. TRANSACCIONES";
            MensajeError = "" + ex;
        }
    }


    void ListarCuentas()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario obUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsSRP(objGen)).ListarCuentas(obUse.SCodigoEmp, lblCodIp.Text, out sError);

            if (sError.Length == 0)
            {
                grdCuentas.DataSource = dt.Tables[0];
                grdCuentas.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CUENTAS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarConTrans(string sTipoTransa, string sCodTransa, out string MensajeError, out string Etiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario obUse = (objUsario)Session["usuarios"];

        try
        {
            Etiqueta = "";
            MensajeError = "";

            DataSet dt = (new clsSRP(objGen)).ListarConceptoTransacciones(obUse.SCodigoEmp, txtMoneda.Text, txtCodProdIn.Text, sCodTransa, "", "0", out sError);
            if (sError.Trim().Length == 0)
            {
                if (sTipoTransa == "INGRESOS")
                {
                    ddlConTransIn.DataTextField = "descripcion";
                    ddlConTransIn.DataValueField = "codigo_concepto";

                    ddlConTransIn.DataSource = dt.Tables[0];
                    ddlConTransIn.DataBind();

                    ddlConTransIn_SelectedIndexChanged(null, null);                    
                }

                if (sTipoTransa == "EGRESOS")
                {
                    ddlCodTransEg.DataTextField = "descripcion";
                    ddlCodTransEg.DataValueField = "codigo_concepto";

                    ddlCodTransEg.DataSource = dt.Tables[0];
                    ddlCodTransEg.DataBind();

                    ddlCodTransEg_SelectedIndexChanged(null, null);
                }

                if (sTipoTransa == "REVERSO")
                {
                    ddlConceptoReverso.DataTextField = "descripcion";
                    ddlConceptoReverso.DataValueField = "codigo_concepto";

                    ddlConceptoReverso.DataSource = dt.Tables[0];
                    ddlConceptoReverso.DataBind();

                    ddlConceptoReverso_SelectedIndexChanged(null, null);
                }

                if (sTipoTransa == "REVERSO_COMISIÓN")
                {
                    ddlConceptoRevComi.DataTextField = "descripcion";
                    ddlConceptoRevComi.DataValueField = "codigo_concepto";

                    ddlConceptoRevComi.DataSource = dt.Tables[0];
                    ddlConceptoRevComi.DataBind();

                    ddlConceptoRevComi_SelectedIndexChanged(null, null);
                }
                //
            }
            else
            {
                Etiqueta = "ERROR : LISTAR CONCEPTOS TRANSACCIÓN";
                MensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            Etiqueta = "Exception : LISTAR CONCEPTOS TRANSACCIÓN";
            MensajeError = "" + ex;
        }
    }

    public void validar(out string sMensaje)
    {
        sMensaje = "";
        foreach (Control c in PnlDatosIP.Controls)
        {
            if (c is TextBox && ((TextBox)c).Text.Length != 0)
            {
                sMensaje = "1";
                return;
            }
        }

    }

    public void ValidaTransa(out string sMensaje)
    {
        sMensaje = "";
        if (txtCodProdIn.Text.Length != 0)
        {
            if (txtCodTransaIngre.Text.Length != 0 && txtCodConcepIngre.Text.Length != 0)
            {
                if (txtCodTransaEgre.Text.Length != 0 && txtCodConceptoEgre.Text.Length != 0)
                {
                    if (txtCodTransaRev.Text.Length != 0 && txtCodConcepRev.Text.Length != 0)
                    {
                        if (txtCodTransaRevComi.Text.Length != 0 && txtCodConcepRevComi.Text.Length != 0)
                        {
                            if (txtCodOtConcepto.Text.Length == 0 && txtCodOtTransa.Text.Length == 0)
                            {
                                sMensaje = "Verificar el Código de Otras Transacciones y Concepto del ***INGRESO DE COMISIÓN";
                            }
                        }
                        else
                        {
                            sMensaje = "Verificar el Código de Transacción y Concepto del **REVERSO DE COMISIÓN**";
                        }
                    }
                    else
                    {
                        sMensaje = "Verificar el Código de Transacción y Concepto del **REVERSO**";
                    }
                }
                else
                {
                    sMensaje ="Verificar el Código de Transacción y Concepto de **EGRESOS** ";
                }
            }
            else
            {
                sMensaje = "Verificar el Código de Transacción y Concepto de **INGRESOS**";
            }
        }
        else
        {
            sMensaje = "Verificar el Código del Producto...";
        }
    }

    void GuardarCuentas()
    {
        try
        {
            string MensajeValida;

            if (lblCodIp.Text.Length == 0)
            {
                if (lblSolicitud.Text == "GRABAR")
                {
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar una de la Instituciones Públicas para Guardar la Información..");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage("Se necesita el Código de la Institución Pública para eliminar el Registro...");
                    return;
                }
            }

            validar(out MensajeValida);
            if (MensajeValida != "1")
            {
                OKMessageBox1.ShowMessage("Verificar la Configuración de Datos de la Institución Pública...");
                return;
            }

            ValidaTransa(out MensajeValida);
            if (MensajeValida.Length != 0)
            {
                OKMessageBox1.ShowMessage(MensajeValida,"VALIDA DATOS DE TRANSACCIONES");
                return;
            }
            
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            if ((new clsSRP(objGen)).GrabarEliminarCuentasIP(objUse.SCodigoEmp, objUse.SCodigoUser, lblCodIp.Text, txtNumCuenta.Text, txtCtaBce.Text, txtCtaIp.Text,
                                                             txtCodConceptoIngreso.Text, txtDescConIn.Text, txtCodProdIn.Text, txtCodTransaIngre.Text,
                                                             txtCodConcepIngre.Text, txtCodProdIn.Text, txtCodTransaEgre.Text, txtCodConceptoEgre.Text,
                                                             txtApBCE.Text, txtCodProdIn.Text, txtCodTransaRev.Text, txtCodConcepRev.Text, txtCodProdIn.Text,
                                                             txtCodTransaRevComi.Text,txtCodConcepRevComi.Text,txtCodOtTransa.Text,txtCodOtConcepto.Text, lblSolicitud.Text,
                                                             ddlValPorc.SelectedValue,txtValComision.Text,out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblSolicitud.Text == "GRABAR")
                    {
                        OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                        ListarCuentas();
                        btnNuevo_Click(null, null);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Los Datos se Eliminaron Exitosamente...");
                        ListarCuentas();
                        btnNuevo_Click(null, null);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CUENTA INSTITUCIÓN PÚBLICA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CUENTA INSTITUCIÓN PÚBLICA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CUENTA INSTITUCIÓN PÚBLICA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CUENTA INSTITUCIÓN PÚBLICA");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CUENTA INSTITUCIÓN PÚBLICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CUENTA INSTITUCIÓN PÚBLICA");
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
        if (lblElimina.Text == "1")
        {
            lblSolicitud.Text = null;
            lblSolicitud.Text = "ELIMINAR";
            GuardarCuentas();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Registro para Eliminarlo...");
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //btnNuevo_Click(null, null);
    }
    protected void grdRelacionCartera_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdInstituciones.Rows.Count; i++)
                    grdInstituciones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdInstituciones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                lblCodIp.Text = ((Label)grdInstituciones.Rows[rowNum].FindControl("lblCodIpGRD")).Text;

                ListarCuentas();
                btnNuevo_Click(null, null);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INSTITUCION PUBLICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INSTITUCION PUBLICA");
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
    protected void grdCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdInstituciones.Rows.Count; i++)
                    grdInstituciones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCuentas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                lblCodIp.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_IPGRD")).Text;

                txtNumCuenta.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblNumCuentaGRD")).Text;
                txtCtaBce.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCTA_CTE_IFIGRD")).Text;
                txtCtaIp.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCTA_CTE_IPGRD")).Text;
                txtCodConceptoIngreso.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_CONCEPTO_INGRESOGRD")).Text;
                txtDescConIn.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblDESCRIPCION_CONCEPTO_INGRESOGRD")).Text;
                
                //*****PRODUCTO
                txtCodProdIn.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_PRODUCTO_IGRD")).Text;
                ddlCodProdIn.SelectedValue = txtCodProdIn.Text;
               
                //*****INGRESOS
                ddlTransaIn.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_TRANSACCION_IGRD")).Text;
                ddlTransaIn_SelectedIndexChanged(null, null);

                try
                {
                    ddlConTransIn.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_CONCEPTO_IGRD")).Text;
                    ddlConTransIn_SelectedIndexChanged(null, null);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("Actualizar los Ingresos...");
                }

                //*****EGRESOS
                ddlTransaEg.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_TRANSACCION_EGRD")).Text;
                ddlTransaEg_SelectedIndexChanged(null, null);

                ddlCodTransEg.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_CONCEPTO_EGRD")).Text;
                ddlCodTransEg_SelectedIndexChanged(null, null);
                
                txtApBCE.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblDOCUMENTO_APROBACION_BCEGRD")).Text;

                //*****REVERSO
                ddlTransaReverso.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_TRANSA_REVERSOGRD")).Text;
                ddlTransaReverso_SelectedIndexChanged(null, null);

                ddlConceptoReverso.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCODIGO_CONCEPTO_REVERSOGRD")).Text;
                ddlConceptoReverso_SelectedIndexChanged(null, null);

                //*****REVERSO COMISION
                ddlTransaRevComi.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCodTransaRevComGRD")).Text;
                ddlTransaRevComi_SelectedIndexChanged(null, null);

                ddlConceptoRevComi.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCodConcepRevComGRD")).Text;
                ddlConceptoRevComi_SelectedIndexChanged(null, null);

                //*****INGRESO OT. TRANSACCION
                ddlOtTransa.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCodOTTransaGRD")).Text;
                ddlOtTransa_SelectedIndexChanged(null, null);

                //*****INGRESO OT. CONCEPTO
                ddlOtConcepto.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCodOTConceptoGRD")).Text;
                ddlOtConcepto_SelectedIndexChanged(null, null);

                //******VALOR DE LA COMISION
                try
                {
                    ddlValPorc.SelectedValue = ((Label)grdCuentas.Rows[rowNum].FindControl("lblValPocRubGRD")).Text;
                }
                catch (Exception ex)
                {

                }

                txtValComision.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblValorRubGRD")).Text;

                lblElimina.Text = "1";
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CUENTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CUENTA");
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

    protected void ddlCodProdIn_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProdIn.Text = ddlCodProdIn.SelectedValue;
        ListarTransacciones(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

    protected void ddlTransaIn_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTransaIngre.Text = ddlTransaIn.SelectedValue;

        ListarConTrans("INGRESOS",txtCodTransaIngre.Text,out sMensajeError,out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta + " INGRESOS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta + " INGRESOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlTransaEg_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTransaEgre.Text = ddlTransaEg.SelectedValue;

        ListarConTrans("EGRESOS", txtCodTransaEgre.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta +" EGRESOS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta +" EGRESOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlCodTransEg_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodConceptoEgre.Text = ddlCodTransEg.SelectedValue;
    }
    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = ddlMoneda.SelectedValue;
    }

    protected void ddlTransaReverso_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTransaRev.Text = ddlTransaReverso.SelectedValue;

        ListarConTrans("REVERSO", txtCodTransaRev.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta + "REVERSO");
            return;
        }
    }
    protected void ddlConTransIn_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodConcepIngre.Text = ddlConTransIn.SelectedValue;
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/SRP/AsignacionCuentas.aspx");
    }
    
    protected void ddlConceptoReverso_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodConcepRev.Text = ddlConceptoReverso.SelectedValue;
    }
    protected void ddlTransaRevComi_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTransaRevComi.Text = ddlTransaRevComi.SelectedValue;
        ListarConTrans("REVERSO_COMISIÓN", txtCodTransaRevComi.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta + "REVERSO_COMISIÓN");
            return;
        }
    }
    protected void ddlConceptoRevComi_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodConcepRevComi.Text = ddlConceptoRevComi.SelectedValue;
    }
    
    protected void ddlOtTransa_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodOtTransa.Text = ddlOtTransa.SelectedValue;
        ListConceptosOTRTransa(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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
    protected void ddlOtConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodOtConcepto.Text = ddlOtConcepto.SelectedValue;
    }

    protected void btnMantenimiento_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "MantenimientoIP.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        lblElimina.Text = null;

        txtNumCuenta.Text = null;
        txtCtaBce.Text = null;
        txtCtaIp.Text = null;
        txtCodConceptoIngreso.Text = null;
        txtDescConIn.Text = null;
        txtApBCE.Text = null;

        ddlValPorc.SelectedIndex = 0;
        txtValComision.Text = null;

        ListarProductos(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

        ListarTransacciones(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

        ListConceptosOTRTransa(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        lblSolicitud.Text = "GRABAR";
        GuardarCuentas();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar el Registro Seleccionado?");
    }
}