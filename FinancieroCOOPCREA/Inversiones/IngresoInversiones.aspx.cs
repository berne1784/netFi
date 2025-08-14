using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosInversiones;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;
using CapaDeDatosContabilidad;
using CapaDatosExtremeMediator.Modelos.Generales;
using iTextSharp.text.pdf.codec.wmf;
using CapaDeDatosBanios;

public partial class Inversion_IngresoInversiones : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "INV_INGRE_INVERSION";

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptResourceDefinition myScriptResDef = new ScriptResourceDefinition();
        myScriptResDef.Path = "~/jquery/jquery.min.js";
        myScriptResDef.DebugPath = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.min.js";
        myScriptResDef.CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.js";
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", null, myScriptResDef);

        //if (Session["usuarios"] == null)
        //    Response.Redirect("~/Default.aspx");

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError = "", sError = "";
            dtTransaccion dtransaccion = new dtTransaccion();
            ViewState.Add("infofact", dtransaccion);
            dtransaccion.dsinstitucionorige.Clear();
            dtransaccion.dsImpuesto.Clear();
            btnGrabar.Enabled = true;
            btnAgregar.Enabled = true;
            btnAgregarComiImp.Enabled = true;
            txtFecEm.Text = DateTime.Today.ToString("dd/MM/yyyy");
            TxtFechaCalif.Text = DateTime.Today.ToString("dd/MM/yyyy");
            TxtFechaCompra.Text = DateTime.Today.ToString("dd/MM/yyyy");
            TxtFechaVenc.Text = DateTime.Today.ToString("dd/MM/yyyy");
            try
            {
                //Carga Institucion Origen
                DataSet dsinstorig;
                dsinstorig = (new clsInversiones(objGen)).InstitutoOrigen(out sError);
                if (sError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlInsOrigen.DataSource = dsinstorig.Tables[0];
                    ddlInsOrigen.DataTextField = "INS_NOMBRE";
                    ddlInsOrigen.DataValueField = "INS_CODIGOC";
                    ddlInsOrigen.DataBind();
                    ddlInsOrigen_SelectedIndexChanged(null, null);
                    txtCodInsOrigen.Text = ddlInsOrigen.SelectedValue;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Instituto Origen", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Instituto Origen");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                //Carga Institucion Destino
                DataSet dsinstitucion;
                dsinstitucion = (new clsInversiones(objGen)).InstitutoDestino(out sError);
                if (sError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlInstitutoDestino.DataSource = dsinstitucion.Tables[0];
                    ddlInstitutoDestino.DataTextField = "INS_NOMBRE";
                    ddlInstitutoDestino.DataValueField = "INS_CODIGO";
                    ddlInstitutoDestino.DataBind();
                    ddlInstitutoDestino_SelectedIndexChanged(null, null);
                    txtInstDest.Text = ddlInstitutoDestino.SelectedValue;
                }
                else
                {                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Instituto Destino", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Instituto Destino");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                //Carga Cat Inversion
                DataSet dscatInver;
                dscatInver = (new clsInversiones(objGen)).CantInvSB(out sError);
                if (sError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlCatInver.DataSource = dscatInver.Tables[0];
                    ddlCatInver.DataTextField = "CI_DESCRIPCION";
                    ddlCatInver.DataValueField = "CI_CODIGO";
                    ddlCatInver.DataBind();
                    ddlCatInver_SelectedIndexChanged(null, null);
                    txtCatInst.Text = ddlCatInver.SelectedValue;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Cat Inversion", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Cat Inversion");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                //Carga Tipo Instrumento
                DataSet dstinst;
                dstinst = (new clsInversiones(objGen)).TipInstr(out sError);
                if (sError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlTipoInst.DataSource = dstinst.Tables[0];
                    ddlTipoInst.DataTextField = "TI_DESCRIPCION";
                    ddlTipoInst.DataValueField = "TI_CODIGO";
                    ddlTipoInst.DataBind();
                    ddlTipoInst_SelectedIndexChanged(null, null);
                    txtTipoInstrumento.Text = ddlTipoInst.SelectedValue;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Cat Inversion", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Tipo Instrumento");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                //Carga Cta Corr
                DataSet dsctac;
                dsctac = (new clsInversiones(objGen)).CatRieNormat51(out sError);
                if (sError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlCalRiesgoN.DataSource = dsctac.Tables[0];
                    ddlCalRiesgoN.DataTextField = "CRI_DESCRIPCION";
                    ddlCalRiesgoN.DataValueField = "CRI_CODIGO";
                    ddlCalRiesgoN.DataBind();
                    ddlCalRiesgoN_SelectedIndexChanged(null, null);
                    TxtCalRiesgoNormal.Text = ddlCalRiesgoN.SelectedValue;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Cta Co:", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Cta Co:");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                DataSet dstb;
                dstb = (new clsInversiones(objGen)).TasaBaseSB(out sError);
                if (sError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlTasaBase.DataSource = dstb.Tables[0];
                    ddlTasaBase.DataTextField = "TB_DESCRIPCION";
                    ddlTasaBase.DataValueField = "TB_CODIGO";
                    ddlTasaBase.DataBind();
                    ddlCalRiesgoN_SelectedIndexChanged(null, null);
                    TxtTasaBase.Text = ddlTasaBase.SelectedValue;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Tasa Base Co", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Tasa Base Co:");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                DataSet dsest;
                dsest = (new clsInversiones(objGen)).EstTitulo(out sError);
                if (sError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlEstado.DataSource = dsest.Tables[0];
                    ddlEstado.DataTextField = "ET_DESCRIPCION";
                    ddlEstado.DataValueField = "ET_CODIGO";
                    ddlEstado.DataBind();
                    ddlEstado_SelectedIndexChanged(null, null);
                    txtEstado.Text = ddlEstado.SelectedValue;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Estado", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Estado");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                DataSet dsimp;
                dsimp = (new clsInversiones(objGen)).Impuestos(out sError);
                if (sError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlImpuestos.DataSource = dsimp.Tables[0];
                    ddlImpuestos.DataTextField = "ic_nombre";
                    ddlImpuestos.DataValueField = "ic_codigo";
                    ddlImpuestos.DataBind();
                    ddlImpuestos_SelectedIndexChanged(null, null);
                    txtCodImpuesto.Text = ddlImpuestos.SelectedValue;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Impuestos", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Impuestos");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dtcalificariesgo = (new clsInversiones(objGen)).generalistacalificariesgo(out sError);
                if (sError.Trim().Length == 0)
                {
                    ddlcalificariesgo.DataSource = dtcalificariesgo.Tables[0];
                    ddlcalificariesgo.DataTextField = "CR_DESCRIPCION";
                    ddlcalificariesgo.DataValueField = "CR_CODIGO";
                    ddlcalificariesgo.DataBind();
                    ddlcalificariesgo_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Califica Riesgo", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Califica Riesgo");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INICIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INICIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            #region RML
            string sMensajeError, sEtiqueta;

            txtFechaEmiIngresar.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaVenIngre.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            LstCatalogoCuentas(out sMensajeError, out sEtiqueta);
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

            LstRUCInsFinanciera(out sMensajeError, out sEtiqueta);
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

            LstCalificacinesCred(out sMensajeError, out sEtiqueta);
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

            LstTipoIDInstrumento(out sMensajeError, out sEtiqueta);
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

            LstInstrumento(out sMensajeError, out sEtiqueta);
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

            LstPaises(out sMensajeError, out sEtiqueta);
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

            LstMonedas(out sMensajeError, out sEtiqueta);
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

            LstEstInstrumento(out sMensajeError, out sEtiqueta);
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

            LstTipoEmision(out sMensajeError, out sEtiqueta);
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

            LstNuevoEmisor(out sMensajeError, out sEtiqueta);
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

            LstRML(out sMensajeError, out sEtiqueta);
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
            #endregion

        }
    }

    #region RML
    private void LstCatalogoCuentas(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaCatalogoCuentas(out sError);
            if (sError.Length == 0)
            {
                ddlCatalogoCuentas.DataValueField = "CODIGO";
                ddlCatalogoCuentas.DataTextField = "DESCRIPCION";

                ddlCatalogoCuentas.DataSource = ds.Tables[0];
                ddlCatalogoCuentas.DataBind();

                ddlCatalogoCuentas_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstRUCInsFinanciera(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaRUCInsFinanciera(out sError);
            if (sError.Length == 0)
            {
                ddlRUCInsFinanciera.DataValueField = "RUC";
                ddlRUCInsFinanciera.DataTextField = "ENTIDAD_FINANCIERA";

                ddlRUCInsFinanciera.DataSource = ds.Tables[0];
                ddlRUCInsFinanciera.DataBind();

                ddlRUCInsFinanciera_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : RUC INS. FINANCIERA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : RUC INS. FINANCIERA";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstCalificacinesCred(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaCalificacionesCred(out sError);
            if (sError.Length == 0)
            {
                ddlCalificacionCred.DataValueField = "CODIGO";
                ddlCalificacionCred.DataTextField = "CALIFICADORA_CRED";

                ddlCalificacionCred.DataSource = ds.Tables[0];
                ddlCalificacionCred.DataBind();

                ddlCalificacionCred_SelectedIndexChanged(null, null);

                ddlCalificadoraEmisor.DataValueField = "CODIGO";
                ddlCalificadoraEmisor.DataTextField = "CALIFICADORA_CRED";

                ddlCalificadoraEmisor.DataSource = ds.Tables[0];
                ddlCalificadoraEmisor.DataBind();

                ddlCalificadoraEmisor_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstTipoIDInstrumento(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaTipoIDInstrumento(out sError);
            if (sError.Length == 0)
            {
                ddlTipoIDInstrumento.DataValueField = "CODIGO";
                ddlTipoIDInstrumento.DataTextField = "IDENTIFICACION";

                ddlTipoIDInstrumento.DataSource = ds.Tables[0];
                ddlTipoIDInstrumento.DataBind();

                ddlTipoIDInstrumento_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstInstrumento(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaInstrumento(out sError);
            if (sError.Length == 0)
            {

                ddlInstrumento.DataValueField = "CODIGO";
                ddlInstrumento.DataTextField = "INSTRUMENTO";

                ddlInstrumento.DataSource = ds.Tables[0];
                ddlInstrumento.DataBind();

                ddlInstrumento_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstPaises(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaPaises(out sError);
            if (sError.Length == 0)
            {
                ddlPaises.DataValueField = "CODIGO";
                ddlPaises.DataTextField = "PAIS";

                ddlPaises.DataSource = ds.Tables[0];
                ddlPaises.DataBind();

                ddlPaises_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstMonedas(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaMonedas(out sError);
            if (sError.Length == 0)
            {
                ddlMonedas.DataValueField = "CODIGO";
                ddlMonedas.DataTextField = "MONEDA";

                ddlMonedas.DataSource = ds.Tables[0];
                ddlMonedas.DataBind();

                ddlMonedas_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstEstInstrumento(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaEstIntrumento(out sError);
            if (sError.Length == 0)
            {
                ddlEstadoInstrumento.DataValueField = "CODIGO";
                ddlEstadoInstrumento.DataTextField = "ESTADO_TITULO";

                ddlEstadoInstrumento.DataSource = ds.Tables[0];
                ddlEstadoInstrumento.DataBind();

                ddlEstadoInstrumento_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstTipoEmision(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaTipoEmision(out sError);
            if (sError.Length == 0)
            {

                ddlTipoEmision.DataValueField = "CODIGO";
                ddlTipoEmision.DataTextField = "ESTADO_TITULO";

                ddlTipoEmision.DataSource = ds.Tables[0];
                ddlTipoEmision.DataBind();

                ddlTipoEmision_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstNuevoEmisor(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaNuevoEmisor(out sError);
            if (sError.Length == 0)
            {
                ddlNuevoEmisor.DataValueField = "CODIGO";
                ddlNuevoEmisor.DataTextField = "ESTADO_TITULO";

                ddlNuevoEmisor.DataSource = ds.Tables[0];
                ddlNuevoEmisor.DataBind();

                ddlNuevoEmisor_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void LstRML(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).RecuperaRML(out sError);
            if (sError.Length == 0)
            {
                grdRML.DataSource = ds.Tables[0];
                grdRML.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTA CATALOGOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sError;

        try
        {
            if ((new clsRML((objGeneral)Session["servidor"])).EliminarRML(lblSecuenciaAUX.Text, out sError))
            {
                OKMessageBox1.ShowMessage("La informacion se elimino exitosamente.");
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion

    protected void ddlInstitutoDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sPV_Error = "", sError = "";
        try
        {
            txtInstDest.Text = ddlInstitutoDestino.SelectedValue;

           DataSet ds = (new clsInversiones((objGeneral)Session["servidor"])).DatosInstituciones(ddlInstitutoDestino.SelectedValue, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    /*lblCodigoCalificacion.Text = ds.Tables[0].Rows[0]["ce_codigo"].ToString();
                    lblCalificacion.Text =  ds.Tables[0].Rows[0]["ce_syp"].ToString();

                    lblCodigoCaliRiesgo.Text = ds.Tables[0].Rows[0]["cr_codigo"].ToString();
                    lblCaliRiesgo.Text = ds.Tables[0].Rows[0]["cr_descripcion"].ToString();*/
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : SELECCIONAR INSTITUCIONES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : SELECCIONAR INSTITUCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCINAR INSTITUCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCINAR INSTITUCIONES");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INSTITUCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INSTITUCIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlInsOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodInsOrigen.Text = ddlInsOrigen.SelectedValue;
    }

    protected void ddlCatInver_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCatInst.Text = ddlCatInver.SelectedValue;
    }

    protected void ddlTipoInst_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoInstrumento.Text = ddlTipoInst.SelectedValue;
    }

    protected void ddlCtaCtoMad_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtCtaCrrMad.Text = ddlCtaCtoMad.SelectedValue;
    }

    protected void ddlCalRiesgoN_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtCalRiesgoNormal.Text = ddlCalRiesgoN.SelectedValue;
    }

    protected void ddlTasaBase_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtTasaBase.Text = ddlTasaBase.SelectedValue;
    }

    protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtEstado.Text = ddlEstado.SelectedValue;
    }

    protected void ddlImpuestos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodImpuesto.Text = ddlImpuestos.SelectedValue;
    }


    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError = "", sError = "";
            //Carga de Variables
            if (grdFuenteOrigen.Rows.Count < 1 || grdFuenteOrigen.Rows.Count > 1)
            {
                OKMessageBox1.ShowMessage("Ingrese un solo Registro en Institucion de Origen");
                return;
            }
            if (grdComiImpuestos.Rows.Count > 1)
            {
                OKMessageBox1.ShowMessage("Ingrese un solo registro en Impuesto");
                return;
            }

            if (Convert.ToDateTime(TxtFechaCalif.Text) > Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy")))
            {
                OKMessageBox1.ShowMessage("La fecha de calificación no puede ser mayor a la actual.");
                return;
            }

            string codintor = "", instvalor = "", codimp = "", valorimp = "", instdest = "", catinv = "", tipoinst, fechae = "", diasplazo = "",
                   fechacompra = "", fechaven = "", cod_mad = "", calriesn = "", tasab = "", tasaint = "", valornom = "", baseCal = "", valorcom = "", provinter = "",
                   fechacal = "", estado = "", comprobante = "";
            foreach (GridViewRow rw in grdFuenteOrigen.Rows)
            {
                Label lbl1 = ((Label)grdFuenteOrigen.Rows[rw.RowIndex].FindControl("lblCodigoGRDFUEORIGEN"));
                Label lbl2 = ((Label)grdFuenteOrigen.Rows[rw.RowIndex].FindControl("lblValorGRDFUEORIGEN"));
                codintor = lbl1.Text;//inst origen
                instvalor = lbl2.Text;//valor inst or
            }
            foreach (GridViewRow rw2 in grdComiImpuestos.Rows)
            {
                Label lbl1 = ((Label)grdComiImpuestos.Rows[rw2.RowIndex].FindControl("lblCodigoGRDCOMIIMPUESTOS"));
                Label lbl2 = ((Label)grdComiImpuestos.Rows[rw2.RowIndex].FindControl("lblValorGRDCOMIIMPUESTOS"));
                codimp = lbl1.Text;//impuesto
                valorimp = lbl2.Text;//valor impuesto
            }
            if (grdComiImpuestos.Rows.Count == 0)
            {
                codimp = "1";//impuesto
                valorimp = "0";//valor impuesto
            }
            instdest = txtInstDest.Text;//cod inst dest
            catinv = txtCatInst.Text;//cat inver
            tipoinst = txtTipoInstrumento.Text;//tipo instr
            fechae = txtFecEm.Text;//fecha emsion
            diasplazo = TxtDiasPlazo.Text;//dias plazo
            fechacompra = TxtFechaCompra.Text;//fecha compra
            fechaven = TxtFechaVenc.Text;//fecha vencimiento
            calriesn = TxtCalRiesgoNormal.Text;//calificacion riesgo
            cod_mad = TxtCtaCrrMad.Text;//cod maduracion
            tasab = TxtTasaBase.Text;//tasa base
            tasaint = TxtTasaInteres.Text;//tasa interes
            valornom = TxtValorDominal.Text;//valor nominal
            baseCal = ddlBaseCalculo.SelectedValue;
            valorcom = TxtValorCompra.Text; //valor compra
            provinter = TxtProvInt.Text; //prov interes
            fechacal = TxtFechaCalif.Text; // fecha calificacion
            estado = txtEstado.Text; // estado 
            comprobante = txtComprobante.Text; //comprobante
            string codNumer = "";

            bool b = (new clsInversiones(objGen)).GuardarPlazosFijos(((objUsario)Session["usuarios"]).SCodigoEmp, codintor, instvalor, codimp, valorimp,
                instdest, catinv, tipoinst, comprobante, "1", fechae, fechacompra, diasplazo, fechaven, tasab, tasaint, valornom, baseCal, valorcom, provinter,
                ((objUsario)Session["usuarios"]).SCodigoUser, cod_mad, calriesn, estado,fechacal, txtidcaliriesgo.Text , txtidcalificaccion.Text, out sPVError, out sError, out codNumer);
            if (b)
            {
                if (sError.Trim().Length == 0)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Grabado Correctamente");
                        btnGrabar.Enabled = false;
                        btnAgregar.Enabled = false;
                        btnAgregarComiImp.Enabled = false;
                        txtNumCompr.Text = codNumer;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PLAZOS FIJOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PLAZOS FIJOS");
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
                    //OKMessageBox1.ShowMessage("Error al Grabar en Procedimiento:" + sError + sPVError);

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PLAZOS FIJOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PLAZOS FIJOS");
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
                //OKMessageBox1.ShowMessage("Error al Grabar:" + sError + sPVError);

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PLAZOS FIJOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PLAZOS FIJOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void TxtDiasPlazo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError = "", sError = "";
            DataSet dscodmad;
            dscodmad = (new clsInversiones(objGen)).obtieneTiempoMad(((objUsario)Session["usuarios"]).SCodigoEmp, txtFecEm.Text, TxtDiasPlazo.Text, txtCatInst.Text, txtInstDest.Text, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    //Carga DDL tipo Doc
                    ddlCtaCtoMad.DataSource = dscodmad.Tables[0];
                    ddlCtaCtoMad.DataTextField = "descripcion_cuenta";
                    ddlCtaCtoMad.DataValueField = "cue_codigo_maduracion";
                    ddlCtaCtoMad.DataBind();
                    ddlCtaCtoMad_SelectedIndexChanged(null, null);
                    TxtCtaCrrMad.Text = ddlCtaCtoMad.SelectedValue;
                    TxtFechaVenc.Text = Convert.ToDateTime(dscodmad.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : Error al Cargar Cod.Mad", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : Error al Cargar Cod.Mad");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Cod.Mad", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Cod.Mad");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIAS PLAZO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIAS PLAZO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "BuscarInversiones.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtNumCompr_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ///Borro todo
            dtTransaccion dtransaccion = new dtTransaccion();
            ViewState.Add("infofact", dtransaccion);
            dtransaccion.dsinstitucionorige.Clear();
            dtransaccion.dsImpuesto.Clear();
            grdComiImpuestos.DataSource = null;
            grdComiImpuestos.DataBind();
            grdFuenteOrigen.DataSource = null;
            grdFuenteOrigen.DataBind();

            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError = "", sError = "";
            string numComp = txtNumCompr.Text;
            DataSet dsinv;
            dsinv = (new clsInversiones(objGen)).BuscaPF(((objUsario)Session["usuarios"]).SCodigoEmp, numComp, out sError);
            if (sError.Trim().Length == 0)
            {
                if (dsinv.Tables[0].Rows.Count > 0 && dsinv.Tables[1].Rows.Count > 0 && dsinv.Tables[2].Rows.Count > 0)
                {
                    //Pasamos table[2] - imp
                    foreach (DataRow rw in dsinv.Tables[2].Rows)
                    {
                        dtransaccion.dsinstitucionorige.Rows.Add(rw[0], rw[1], rw[2]);
                    }
                    grdFuenteOrigen.DataSource = dtransaccion.dsinstitucionorige;
                    grdFuenteOrigen.DataBind();
                    //Pasamos table[1] - inst or
                    foreach (DataRow rw in dsinv.Tables[1].Rows)
                    {
                        dtransaccion.dsImpuesto.Rows.Add(rw[0], rw[1], rw[2]);
                    }
                    grdComiImpuestos.DataSource = dtransaccion.dsImpuesto;
                    grdComiImpuestos.DataBind();
                    //Pasamos table[0] - Tabla Grande
                    ddlInstitutoDestino.SelectedValue = dsinv.Tables[0].Rows[0]["ins_codigo"].ToString();
                    ddlInstitutoDestino_SelectedIndexChanged(null, null);
                    ddlCatInver.SelectedValue = dsinv.Tables[0].Rows[0]["ci_codigo"].ToString();
                    ddlCatInver_SelectedIndexChanged(null, null);
                    ddlTipoInst.SelectedValue = dsinv.Tables[0].Rows[0]["ti_codigo"].ToString();
                    ddlTipoInst_SelectedIndexChanged(null, null);
                    txtComprobante.Text = dsinv.Tables[0].Rows[0]["pf_comprobante"].ToString();
                    txtNumCompr.Text = dsinv.Tables[0].Rows[0]["pf_numero"].ToString();
                    txtFecEm.Text = Convert.ToDateTime(dsinv.Tables[0].Rows[0]["pf_fechaemi"].ToString()).ToString("dd/MM/yyyy");
                    TxtFechaCompra.Text = Convert.ToDateTime(dsinv.Tables[0].Rows[0]["pf_fechacom"].ToString()).ToString("dd/MM/yyyy");
                    TxtFechaVenc.Text = Convert.ToDateTime(dsinv.Tables[0].Rows[0]["pf_fechaven"].ToString()).ToString("dd/MM/yyyy");
                    TxtDiasPlazo.Text = dsinv.Tables[0].Rows[0]["pf_diasplazo"].ToString();

                    txtidcalificaccion.Text = dsinv.Tables[0].Rows[0]["CE_CODIGO"].ToString();//txtidcalificaccion
                    txtdetcalificacion.Text = dsinv.Tables[0].Rows[0]["CE_SYP"].ToString();

                    ddlcalificariesgo.SelectedValue = dsinv.Tables[0].Rows[0]["CR_CODIGO"].ToString();//txtidcaliriesgo
                    ddlcalificariesgo_SelectedIndexChanged(null, null);
                    
                    ///////////////////////////////////////////


                    try
                    {
                        DataSet dscodmad;
                        dscodmad = (new clsInversiones(objGen)).obtieneTiempoMad(((objUsario)Session["usuarios"]).SCodigoEmp, txtFecEm.Text, TxtDiasPlazo.Text, txtCatInst.Text, txtInstDest.Text, out sPVError, out sError);
                        if (sError.Trim().Length == 0)
                        {
                            if (sPVError.Trim().Length == 0)
                            {
                                //Carga DDL tipo Doc
                                ddlCtaCtoMad.DataSource = dscodmad.Tables[0];
                                ddlCtaCtoMad.DataTextField = "descripcion_cuenta";
                                ddlCtaCtoMad.DataValueField = "cue_codigo_maduracion";
                                ddlCtaCtoMad.DataBind();
                                ddlCtaCtoMad_SelectedIndexChanged(null, null);
                                TxtCtaCrrMad.Text = ddlCtaCtoMad.SelectedValue;
                                //cambio para que no se realice de nuevo el calculo y no se cambie el campo TxtFechaVenc, se inhabilita el campo
                                // TxtFechaVenc.Text = Convert.ToDateTime(dscodmad.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : Error al Cargar Cod.Mad1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : Error al Cargar Cod.Mad1");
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
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Cod.Mad1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Cod.Mad1");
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIEMPO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIEMPO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    ///////////////////////////////////////////
                    if (dsinv.Tables[0].Rows[0]["cue_codigo_maduracion"].ToString() != "")
                    {
                        ddlCtaCtoMad.SelectedValue = dsinv.Tables[0].Rows[0]["cue_codigo_maduracion"].ToString();
                        ddlCtaCtoMad_SelectedIndexChanged(null, null);
                    }
                    if(dsinv.Tables[0].Rows[0]["cri_codigo"].ToString() != "")
                    {
                        ddlCalRiesgoN.SelectedValue = dsinv.Tables[0].Rows[0]["cri_codigo"].ToString();
                        ddlCalRiesgoN_SelectedIndexChanged(null, null);
                    }
                    ddlTasaBase.SelectedValue = dsinv.Tables[0].Rows[0]["tb_codigo"].ToString();
                    ddlTasaBase_SelectedIndexChanged(null, null);
                    TxtTasaInteres.Text = dsinv.Tables[0].Rows[0]["pf_tasint"].ToString();
                    TxtValorDominal.Text = dsinv.Tables[0].Rows[0]["pf_valnom"].ToString();
                    if(dsinv.Tables[0].Rows[0]["pf_base_calculo_interes"].ToString() != "")
                    {
                        ddlBaseCalculo.SelectedValue = dsinv.Tables[0].Rows[0]["pf_base_calculo_interes"].ToString();
                    }
                    TxtValorCompra.Text = dsinv.Tables[0].Rows[0]["pf_valcom"].ToString();
                    TxtProvInt.Text = dsinv.Tables[0].Rows[0]["pf_provint"].ToString();

                    //TxtFechaCalif.Text = Convert.ToDateTime(dsinv.Tables[0].Rows[0]["fecha_ultima_Calificacion"].ToString()).ToString("dd/MM/yyyy");
                    TxtFechaCalif.Text = dsinv.Tables[0].Rows[0]["fecha_ultima_Calificacion"].ToString().Length==0? "": Convert.ToDateTime(dsinv.Tables[0].Rows[0]["fecha_ultima_Calificacion"].ToString()).ToString("dd/MM/yyyy");
                    
                    ddlEstado.SelectedValue = dsinv.Tables[0].Rows[0]["et_codigo"].ToString();
                    ddlEstado_SelectedIndexChanged(null, null);
                    //cambio para que no se realice de nuevo el calculo y no se cambie el campo TxtFechaVenc, se inhabilita el campo
                    //TxtDiasPlazo_TextChanged(null, null);
                    btnGrabar.Enabled = false;
                    btnAgregar.Enabled = false;
                    btnAgregarComiImp.Enabled = false;
                }
                else
                {
                    OKMessageBox1.ShowMessage("Las Tablas no estan completas");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error en Num Comprobante", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error en Num Comprobante");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR INVERSION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR INVERSION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        //Borro todo
        dtTransaccion dtransaccion = new dtTransaccion();
        ViewState.Add("infofact", dtransaccion);
        dtransaccion.dsinstitucionorige.Clear();
        dtransaccion.dsImpuesto.Clear();
        grdComiImpuestos.DataSource = null;
        grdComiImpuestos.DataBind();
        grdFuenteOrigen.DataSource = null;
        grdFuenteOrigen.DataBind();
        TxtValorCompra.Text = "";
        txtValorImp.Text = "";
        txtValorInsOrigen.Text = "";
        txtComprobante.Text = "";
        txtNumCompr.Text = "";
        txtFecEm.Text = DateTime.Today.ToString("dd/MM/yyyy");
        TxtFechaCalif.Text = DateTime.Today.ToString("dd/MM/yyyy");
        TxtFechaCompra.Text = DateTime.Today.ToString("dd/MM/yyyy");
        TxtFechaVenc.Text = DateTime.Today.ToString("dd/MM/yyyy");
        TxtValorDominal.Text = "";
        TxtProvInt.Text = "";
        TxtDiasPlazo.Text = "";
        btnGrabar.Enabled = true;
        btnAgregar.Enabled = true;
        btnAgregarComiImp.Enabled = true;

        Response.Redirect("IngresoInversiones.aspx");
    }

    protected void ddlBaseCalculo_SelectedIndexChanged(object sender, EventArgs e)
    {
        decimal provint = (((Convert.ToDecimal(TxtValorDominal.Text)) * ((Convert.ToDecimal(TxtTasaInteres.Text)) / 100)) * ((Convert.ToDecimal(TxtDiasPlazo.Text)) / (Convert.ToDecimal(ddlBaseCalculo.SelectedValue))));
        TxtProvInt.Text = provint.ToString("###############0.00");
    }

    protected void TxtValorDominal_TextChanged(object sender, EventArgs e)
    {
        decimal provint = (((Convert.ToDecimal(TxtValorDominal.Text)) * ((Convert.ToDecimal(TxtTasaInteres.Text)) / 100)) * ((Convert.ToDecimal(TxtDiasPlazo.Text)) / (Convert.ToDecimal(ddlBaseCalculo.SelectedValue))));
        TxtProvInt.Text = provint.ToString("###############0.00");
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string valor = txtValorInsOrigen.Text;
        string codinstor = txtCodInsOrigen.Text;
        string descripcion = ddlInsOrigen.SelectedItem.ToString();

        dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];

        dtransaccion.dsinstitucionorige.Rows.Add(codinstor, descripcion, valor);
        ViewState["infofact"] = dtransaccion;
        grdFuenteOrigen.DataSource = dtransaccion.dsinstitucionorige;
        grdFuenteOrigen.DataBind();
        txtValorInsOrigen.Text = "";
    }

    protected void btnAgregarComiImp_Click(object sender, EventArgs e)
    {
        string valor = txtValorImp.Text;
        string codimp = txtCodImpuesto.Text;
        string descripcion = ddlImpuestos.SelectedItem.ToString();

        dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];

        dtransaccion.dsImpuesto.Rows.Add(codimp, descripcion, valor);
        ViewState["infofact"] = dtransaccion;
        grdComiImpuestos.DataSource = dtransaccion.dsImpuesto;
        grdComiImpuestos.DataBind();
        txtValorImp.Text = "";
    }

    protected void btnalificacion_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "Inversioncalificacionpopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender2.OnCancelScript = "CancelarLG()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtender2.Show();
    }

    protected void ddlcalificariesgo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtidcaliriesgo.Text = ddlcalificariesgo.SelectedValue;
    }

    #region RML
    protected void ddlCatalogoCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCatalogoCta.Text = ddlCatalogoCuentas.SelectedValue;
    }

    protected void ddlRUCInsFinanciera_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodRucInfFinan.Text = ddlRUCInsFinanciera.SelectedValue;
    }

    protected void ddlCalificadoraEmisor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCalificadoraEmisor.Text = ddlCalificadoraEmisor.SelectedValue;
    }

    protected void btnBuscaCalificacion_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/Contabilidad/PopupContaRMLCalificacion.aspx?codigo=hidCodL1&nombre=hidNomL1");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('CAL')";
        ModalPopupExtender1.Show();
    }

    protected void ddlCalificacionCred_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoCaliCred.Text = ddlCalificacionCred.SelectedValue;
    }

    protected void ddlTipoIDInstrumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipIDInstrumento.Text = ddlTipoIDInstrumento.SelectedValue;
    }

    protected void ddlInstrumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoInstrumento.Text = ddlInstrumento.SelectedValue;
    }

    protected void ddlPaises_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoPaises.Text = ddlPaises.SelectedValue;
    }

    protected void ddlMonedas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoMonedas.Text = ddlMonedas.SelectedValue;
    }

    protected void ddlEstadoInstrumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoEstInstrumento.Text = ddlEstadoInstrumento.SelectedValue;
    }

    protected void ddlTipoEmision_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoEmision.Text = ddlTipoEmision.Text;
    }

    protected void ddlNuevoEmisor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoNuevoEmisor.Text = ddlNuevoEmisor.SelectedValue;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensaje, sPV_Error, sMensajeError, sEtiqueta, sError;
        try
        {
            if ((new clsRML((objGeneral)Session["servidor"])).GuardarRML("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, lblSecuencia.Text,
                                                              txtCodCatalogoCta.Text, ddlCatalogoCuentas.SelectedItem.ToString(), txtCodRucInfFinan.Text, txtCalificacionEmisor.Text, txtCodCalificadoraEmisor.Text,
                                                              txtIDCustodio.Text, txtCodigoCalificacion.Text, txtCodigoCaliCred.Text, txtIndentificacionIntrumento.Text, txtCodigoTipIDInstrumento.Text, txtCodigoInstrumento.Text, txtFechaEmiIngresar.Text, txtFechaVenIngre.Text, txtCodigoCaliCred.Text,
                                                              txtCodigoCaliCred.Text, txtCodigoPaises.Text, txtCodigoMonedas.Text, "1", txtTasaInteresCupon.Text, txtPeriodoPago.Text, "0",
                                                              "0", "0", "0", "0", txtCodigoEstInstrumento.Text, txtCodigoTipoEmision.Text, txtCodigoNuevoEmisor.Text, "N",
                                                              out sMensaje, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    LstRML(out sMensajeError, out sEtiqueta);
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

                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCaliEmisor_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/Contabilidad/PopupContaRMLCalificacion.aspx?codigo=hidCodL1&nombre=hidNomL1");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('EMI')";
        ModalPopupExtender1.Show();
    }

    protected void grdRML_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdRML.Rows.Count; i++)
                    grdRML.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRML.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuencia.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblSecuenciaGRDRML")).Text;

                try
                {
                    ddlCatalogoCuentas.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCodigoGRDRML")).Text;
                    ddlCatalogoCuentas_SelectedIndexChanged(null, null);
                }
                catch (Exception ex)
                {
                    ddlCatalogoCuentas.SelectedIndex = 0;
                    ddlCatalogoCuentas_SelectedIndexChanged(null, null);
                }

                ddlRUCInsFinanciera.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblIDEmisorGRDRML")).Text;
                ddlRUCInsFinanciera_SelectedIndexChanged(null, null);

                txtCalificacionEmisor.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCaliCredEmisorGRDRML")).Text;
                ddlCalificadoraEmisor.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCalificadoraCredEmisorGRDRML")).Text;
                ddlCalificadoraEmisor_SelectedIndexChanged(null, null);

                txtFechaEmiIngresar.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblFechaEmisionGRDRML")).Text;
                txtFechaVenIngre.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblFechaVencimientoGRDRML")).Text;

                txtCodigoCalificacion.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCaliCredEmisorGRDRML")).Text;

                txtIDCustodio.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblIDCustodioGRDRML")).Text;

                ddlCalificacionCred.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCalificadoraCredCustodioGRDRML")).Text;
                ddlCalificacionCred_SelectedIndexChanged(null, null);

                ddlTipoIDInstrumento.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblTipoIDInstrumentoGRDRML")).Text;
                ddlTipoIDInstrumento_SelectedIndexChanged(null, null);

                ddlInstrumento.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblInstrumentoGRDRML")).Text;
                ddlInstrumento_SelectedIndexChanged(null, null);

                txtIndentificacionIntrumento.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblIdentInstrumentoGRDRML")).Text;

                ddlPaises.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblPaisGRDRML")).Text;
                ddlPaises_SelectedIndexChanged(null, null);

                ddlMonedas.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblMonedaGRDRML")).Text;
                ddlMonedas_SelectedIndexChanged(null, null);

                txtTasaInteresCupon.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblTasaInteresCuponGRDRML")).Text;
                txtPeriodoPago.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblPeriodoPagoGRDRML")).Text;

                ddlEstadoInstrumento.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblEstadoInstrumentoGRDRML")).Text;
                ddlEstadoInstrumento_SelectedIndexChanged(null, null);

                ddlTipoEmision.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblTipoEmisionGRDRML")).Text;
                ddlTipoEmision_SelectedIndexChanged(null, null);

                ddlNuevoEmisor.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblPrimEmiNuevoEmiGRDRML")).Text;
                ddlNuevoEmisor_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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
                for (int i = 0; i < grdRML.Rows.Count; i++)
                    grdRML.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRML.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuenciaAUX.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblSecuenciaGRDRML")).Text;

                SINOMessageBox1.ShowMessage("Esta seguro de eliminar la información?");
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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
    #endregion
}