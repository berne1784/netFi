using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosInversiones;
using CapaDeValidacion;

public partial class Inversion_Mantenimiento_Inversiones : System.Web.UI.Page
{
    string sError, sPVError, Mensajes, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "INV_CUENTA_INVERSION";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (!IsPostBack)
        {
            cargar_inicio();

            TabContainer1.ActiveTabIndex = 0;
        }

    }

    void cargar_inicio()
    {
        try
        {
            dtTransaccion dtransaccion = new dtTransaccion();
            ViewState.Add("infofact", dtransaccion);
            //Limpiar Objetos
            txtCodCtaOrg.Text = "";
            txtCta.Text = "";
            txtOrgDes.Text = "";
            txtCodProvInt.Text = "";
            TxtCtaContable.Text = "";
            txtCodCatInv.Text = "";
            txtDiasFin.Text = "";
            txtDiasIni.Text = "";
            TxtCCcoloca.Text = "";
            //Grid
            grdOrigen.DataSource = null;
            grdOrigen.DataBind();
            grdInstituciones.DataSource = null;
            grdInstituciones.DataBind();
            grdInteres.DataSource = null;
            grdInteres.DataBind();
            grdCuentas.DataSource = null;
            grdCuentas.DataBind();
            //Datatables
            dtransaccion.dsOrigen.Clear();
            dtransaccion.dsInteres.Clear();
            dtransaccion.dsCtas.Clear();
            //CARGA DE DDL EN LA PAG
            objGeneral objGen = (objGeneral)Session["servidor"];
            //Grid Principal
            DataSet dsinv = (new clsInversiones(objGen)).obtieneInversiones(out sError);
            if (sError.Trim().Length == 0)
            {
                grdInstituciones.DataSource = dsinv.Tables[0];
                grdInstituciones.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Cargar Datos Instituciones", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Cargar Datos Instituciones");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            ddlCtaOrg_SelectedIndexChanged(null, null);

            DataSet dtorgdes = (new clsInversiones(objGen)).obtieneListaOrgDest(out sError);
            if (sError.Trim().Length == 0)
            {
                ddlCCOrDes.DataSource = dtorgdes.Tables[0];
                ddlCCOrDes.DataTextField = "CUE_DESCRIPCION";
                ddlCCOrDes.DataValueField = "CUE_CODIGO";
                ddlCCOrDes.DataBind();
                ddlCCOrDes_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : obtieneListaOrgDest", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : obtieneListaOrgDest");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtcatinv = (new clsInversiones(objGen)).CantInvSB(out sError);
            if (sError.Trim().Length == 0)
            {
                ddlCatInversion.DataSource = dtcatinv.Tables[0];
                ddlCatInversion.DataTextField = "CI_DESCRIPCION";
                ddlCatInversion.DataValueField = "CI_CODIGO";
                ddlCatInversion.DataBind();
                ddlCatInversion_SelectedIndexChanged(null, null);
                //Siguiente
                ddlProvInt.DataSource = dtcatinv.Tables[0];
                ddlProvInt.DataTextField = "CI_DESCRIPCION";
                ddlProvInt.DataValueField = "CI_CODIGO";
                ddlProvInt.DataBind();
                ddlProvInt_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CantInvSB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CantInvSB");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string cod_cc = txtCodCatInv.Text;

            DataSet dtcc = (new clsInversiones(objGen)).obtieneListasCC(cod_cc, out sError);
            if (sError.Trim().Length == 0)
            {
                ddlCCDescrip.DataSource = dtcc.Tables[0];
                ddlCCDescrip.DataTextField = "CUE_DESCRIPCION";
                ddlCCDescrip.DataValueField = "CUE_CODIGO";
                ddlCCDescrip.DataBind();
                ddlCCDescrip_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : obtieneListasCC", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : obtieneListasCC");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string codcp = txtCodProvInt.Text;
            DataSet dtccl = (new clsInversiones(objGen)).obtieneListaOrgDest(out sError);
            if (sError.Trim().Length == 0)
            {
                ddlCtaContProvInt.DataSource = dtccl.Tables[0];
                ddlCtaContProvInt.DataTextField = "CUE_DESCRIPCION";
                ddlCtaContProvInt.DataValueField = "CUE_CODIGO";
                ddlCtaContProvInt.DataBind();
                ddlCtaContProvInt_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : obtieneListaOrgDest", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : obtieneListaOrgDest");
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

        //Acciones en Botones
        lblAccion.Text = "n";
        btnEliminar.Enabled= false;
        elmensaje.Text = "";
        //Botones
        btnGuardar.Enabled = true;
    }
    
    //Eliminar
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            //    //if (txtRuc.Text.Trim().Length != 0 && txtnombre.Text.Trim().Length != 0 && txtrepresentante.Text.Trim().Length != 0 && txtcedula.Text.Trim().Length != 0)
            //    //{
            //Variables
            dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];

            objGeneral objGen = (objGeneral)Session["servidor"];
            string codInst = lblCodInst.Text;//Cod Inst
            string Accion = "ELIMINAR";
            string CodInstitu = "";
            string sMensaje = "";

            DataSet dsorigdes = new DataSet();
            DataSet dsinvr = new DataSet();
            DataSet dsctas = new DataSet();
            try
            {
                DataTable dtorg = dtransaccion.dsOrigen.Copy();
                dsorigdes.Tables.Add(dtorg);

                DataTable dtinv = dtransaccion.dsInteres.Copy();
                dsinvr.Tables.Add(dtinv);

                DataTable dtctas = dtransaccion.dsCtas.Copy();
                dsctas.Tables.Add(dtctas);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : Error al leer Grids", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : Error al leer Grids");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            bool r = (new clsInversiones(objGen)).GuardarInstituciones(codInst, Accion, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, dsorigdes, dsinvr, dsctas, out sMensaje, out sPVError, out sError, out CodInstitu);
            if (r)
            {
                if (sError.Trim().Length == 0)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Registro Eliminado Correctamente");
                        cargar_inicio();
                        elmensaje.ForeColor = System.Drawing.Color.Green;
                        elmensaje.Text = sMensaje.ToUpper();

                    }
                    else
                    {
                        /*OKMessageBox1.ShowMessage("Error al Elimanar el Registro: " + sPVError);
                        elmensaje.ForeColor = System.Drawing.Color.Red;
                        elmensaje.Text = "Error al Eliminar el Registro: " + sMensaje.ToUpper();*/

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : Error eliminar datos", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : Error eliminar datos");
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
                    /*OKMessageBox1.ShowMessage("Error al Eliminar el Registro: " + sError);
                    elmensaje.ForeColor = System.Drawing.Color.Red;
                    elmensaje.Text = "Error al Eliminar el Registro: " + sError.ToUpper();*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Eliminar Datos", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Eliminar Datos");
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
                /*OKMessageBox1.ShowMessage("Error al Eliminar el Registro: " + sError + sPVError);
                elmensaje.ForeColor = System.Drawing.Color.Red;
                elmensaje.Text = "Error al Eliminar el Registro: " + sError + sPVError;*/

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Eliminar Datos", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Eliminar Datos");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : Error al Eliminar Datos", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : Error al Eliminar Datos");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //Nada
    }

    //Guardar - Editar
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            //    //if (txtRuc.Text.Trim().Length != 0 && txtnombre.Text.Trim().Length != 0 && txtrepresentante.Text.Trim().Length != 0 && txtcedula.Text.Trim().Length != 0)
            //    //{
            //Variables
            dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];

            objGeneral objGen = (objGeneral)Session["servidor"];
            string codInst = lblCodInst.Text;//Cod Inst
            string Accion = "GRABAR";
            string CodInstitu = "";
            string sMensaje = "";

            DataSet dsorigdes = new DataSet();
            DataSet dsinvr = new DataSet();
            DataSet dsctas = new DataSet();
            try
            {
                DataTable dtorg = dtransaccion.dsOrigen.Copy();
                dsorigdes.Tables.Add(dtorg);

                DataTable dtinv = dtransaccion.dsInteres.Copy();
                dsinvr.Tables.Add(dtinv);

                DataTable dtctas = dtransaccion.dsCtas.Copy();
                dsctas.Tables.Add(dtctas);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : Error al leer Grids 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : Error al leer Grids 1");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            bool r = (new clsInversiones(objGen)).GuardarInstituciones(codInst, Accion, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, dsorigdes, dsinvr, dsctas, out sMensaje, out sPVError, out sError, out CodInstitu);
            if (r)
            {
                if (sError.Trim().Length == 0)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Registro Guardado Correctamente");
                        cargar_inicio();
                        elmensaje.ForeColor = System.Drawing.Color.Green;
                        elmensaje.Text = sMensaje.ToUpper();
                        
                    }
                    else
                    {
                        /*OKMessageBox1.ShowMessage("Error al Guardar el Registro: " + sPVError);
                        elmensaje.ForeColor = System.Drawing.Color.Red;
                        elmensaje.Text = "Error al Guardar el Registro: " + sMensaje.ToUpper();*/

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : Error al Guardar el Registro", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : Error al Guardar el Registro");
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
                    /*OKMessageBox1.ShowMessage("Error al Guardar el Registro: " + sError);
                    elmensaje.ForeColor = System.Drawing.Color.Red;
                    elmensaje.Text = "Error al Guardar el Registro: " + sError.ToUpper();*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Grabar Datos", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Grabar Datos");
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
                /*OKMessageBox1.ShowMessage("Error al Guardar el Registro: " + sError + sPVError);
                elmensaje.ForeColor = System.Drawing.Color.Red;
                elmensaje.Text = "Error al Guardar el Registro: " + sError + sPVError;*/

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Grabar Datos", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Grabar Datos");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : Error al Grabar Datos", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : Error al Grabar Datos");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //Nada
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    { }


    protected void Buttoncalificacion_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "Inversioncalificacionpopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtender1.Show();
    }

    protected void grdInstituciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];
            //Datatables
            dtransaccion.dsOrigen.Clear();
            dtransaccion.dsInteres.Clear();
            dtransaccion.dsCtas.Clear();

            elmensaje.Text = "";
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = grdInstituciones.Rows[rowNum].Cells[0].Text;
            lblCodInst.Text = Convert.ToString(sCodigo);
            ////////////////////////////////////////////
            for (int i = 0; i < grdInstituciones.Rows.Count; i++)
            {
                grdInstituciones.Rows[i].BackColor = System.Drawing.Color.White;
            }
            grdInstituciones.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
            ////////////////////////////////////////////
            btnEliminar.Enabled = true;
            btnNuevo.Enabled = true;
            //Consulta para extraer Datos Origen/Destino
            try
            {
                DataSet dsinstuni = (new clsInversiones(objGen)).obtieneListaOrigDest(sCodigo, out sError);
                if (sError.Trim().Length == 0)
                {
                    grdOrigen.DataSource = dsinstuni.Tables[0];
                    grdOrigen.DataBind();

                    foreach (GridViewRow gvr in grdOrigen.Rows)
                    {
                        dtransaccion.dsOrigen.Rows.Add(gvr.Cells[0].Text, gvr.Cells[1].Text, gvr.Cells[2].Text, gvr.Cells[3].Text);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Obtener Cta Origen/Destino", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Obtener Cta Origen/Destino");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : Error al Cargar Cta Origen/Destino:", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : Error al Cargar Cta Origen/Destino:");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //Consulta para extraer Datos Interes
            try
            {
                DataSet dsinter = (new clsInversiones(objGen)).obtieneListaInteres(sCodigo, out sError);
                if (sError.Trim().Length == 0)
                {
                    grdInteres.DataSource = dsinter.Tables[0];
                    grdInteres.DataBind();

                    foreach (GridViewRow gvr2 in grdInteres.Rows)
                    {
                        dtransaccion.dsInteres.Rows.Add(gvr2.Cells[0].Text, gvr2.Cells[1].Text, gvr2.Cells[2].Text, gvr2.Cells[3].Text);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Obtener Interes", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Obtener Interes");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : Error al Cargar Interes", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : Error al Cargar Interes");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            try
            {
                DataSet dsctedad = (new clsInversiones(objGen)).obtieneListaEdades(sCodigo, out sError);
                if (sError.Trim().Length == 0)
                {
                    grdCuentas.DataSource = dsctedad.Tables[0];
                    grdCuentas.DataBind();

                    foreach (GridViewRow gvr3 in grdCuentas.Rows)
                    {
                        dtransaccion.dsCtas.Rows.Add(gvr3.Cells[0].Text, gvr3.Cells[1].Text, gvr3.Cells[2].Text, gvr3.Cells[3].Text, gvr3.Cells[4].Text, gvr3.Cells[5].Text);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Obtener Cta Edades", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Obtener Cta Edades");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : Error al Cargar Cta Edades", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : Error al Cargar Cta Edades");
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


    //SOLO DDLS

    protected void ddlProvInt_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        txtCodProvInt.Text = ddlProvInt.SelectedValue;

        //string codcp = txtCodProvInt.Text;
        //DataSet dtccl = (new clsInversiones(objGen)).obtieneListasCC(codcp, out sError);
        //if (sError.Trim().Length == 0)
        //{
        //    ddlCtaContProvInt.DataSource = dtccl.Tables[0];
        //    ddlCtaContProvInt.DataTextField = "CUE_DESCRIPCION";
        //    ddlCtaContProvInt.DataValueField = "CUE_CODIGO";
        //    ddlCtaContProvInt.DataBind();
        //    ddlCtaContProvInt_SelectedIndexChanged(null, null);
        //}
        //else
        //{
        //    OKMessageBox1.ShowMessage("Error al Cargar Datos: " + sError);
        //}
    }

    protected void ddlCatInversion_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        txtCodCatInv.Text = ddlCatInversion.SelectedValue;
        string codcatinv = txtCodCatInv.Text;

        DataSet dtcc = (new clsInversiones(objGen)).obtieneListasCC(codcatinv, out sError);
        if (sError.Trim().Length == 0)
        {
            ddlCCDescrip.DataSource = dtcc.Tables[0];
            ddlCCDescrip.DataTextField = "CUE_DESCRIPCION";
            ddlCCDescrip.DataValueField = "CUE_CODIGO";
            ddlCCDescrip.DataBind();
            ddlCCDescrip_SelectedIndexChanged(null, null);
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : obtieneListasCC 1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : obtieneListasCC 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void ddlCtaOrg_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCtaOrg.Text = ddlCtaOrg.SelectedValue;
    }

    protected void ddlCCDescrip_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtCCcoloca.Text = ddlCCDescrip.SelectedValue;
    }

    protected void ddlCCOrDes_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtOrgDes.Text = ddlCCOrDes.SelectedValue;
    }

    protected void ddlCtaContProvInt_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtCtaContable.Text = ddlCtaContProvInt.SelectedValue;
    }

    protected void grdOrigen_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            ////////////////////////////////////////////
            for (int i = 0; i < grdOrigen.Rows.Count; i++)
            {
                grdOrigen.Rows[i].BackColor = System.Drawing.Color.White;
            }
            int rowNum = int.Parse(e.CommandArgument.ToString());
            grdOrigen.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;

            GridViewRow row = grdOrigen.Rows[rowNum];

            string CCOrigen = row.Cells[3].Text;
            string tipo = row.Cells[1].Text;
            string cuenta = row.Cells[2].Text;
            ////////////////////////////////////////////
            dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string codInst = lblCodInst.Text;
            string Accion = "ELIMINAR";
            string sMensaje = "";
            string CodInstitu = "";

            bool r = (new clsInversiones(objGen)).EliminarInstitucionesOrigen(codInst, Accion, ((objUsario)Session["usuarios"]).SCodigoUser,((objUsario)Session["usuarios"]).SCodigoEmp, CCOrigen, tipo, cuenta, out sMensaje, out sPVError, out sError, out CodInstitu);
            if (r)
            {
                if (sError.Trim().Length == 0)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Registro Eliminado Correctamente");
                        cargar_inicio();
                        elmensaje.ForeColor = System.Drawing.Color.Green;
                        elmensaje.Text = sMensaje.ToUpper();

                    }
                    else
                    {
                        /*OKMessageBox1.ShowMessage("Error al Elimanar el Registro: " + sPVError);
                        elmensaje.ForeColor = System.Drawing.Color.Red;
                        elmensaje.Text = "Error al Eliminar el Registro: " + sMensaje.ToUpper();*/

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : Error al Eliminar el Registro", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : Error al Eliminar el Registro");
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
                    /*OKMessageBox1.ShowMessage("Error al Eliminar el Registro: " + sError);
                    elmensaje.ForeColor = System.Drawing.Color.Red;
                    elmensaje.Text = "Error al Eliminar el Registro: " + sError.ToUpper();*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Eliminar el Registro", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Eliminar el Registro");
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
                /*OKMessageBox1.ShowMessage("Error al Eliminar el Registro: " + sError + sPVError);
                elmensaje.ForeColor = System.Drawing.Color.Red;
                elmensaje.Text = "Error al Eliminar el Registro: " + sError + sPVError;*/

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Eliminar el Registro", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Eliminar el Registro");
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

    protected void grdInteres_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            ////////////////////////////////////////////
            for (int i = 0; i < grdInteres.Rows.Count; i++)
            {
                grdInteres.Rows[i].BackColor = System.Drawing.Color.White;
            }
            int rowNum = int.Parse(e.CommandArgument.ToString());
            grdInteres.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
            ////////////////////////////////////////////
            GridViewRow row = grdInteres.Rows[rowNum];

            string inciCC = row.Cells[3].Text;
            string inciTipo = row.Cells[2].Text;
            string ciCOd = row.Cells[0].Text;
            ////////////////////////////////////////////
            dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string codInst = lblCodInst.Text;
            string Accion = "ELIMINAR";
            string sMensaje = "";
            string CodInstitu = "";

            bool r = (new clsInversiones(objGen)).EliminarInstitucionesInteres(codInst, Accion, ((objUsario)Session["usuarios"]).SCodigoEmp, inciCC, inciTipo, ciCOd, out sMensaje, out sPVError, out sError, out CodInstitu);
            if (r)
            {
                if (sError.Trim().Length == 0)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Registro Eliminado Correctamente");
                        cargar_inicio();
                        elmensaje.ForeColor = System.Drawing.Color.Green;
                        elmensaje.Text = sMensaje.ToUpper();

                    }
                    else
                    {
                        /*OKMessageBox1.ShowMessage("Error al Elimanar el Registro: " + sPVError);
                        elmensaje.ForeColor = System.Drawing.Color.Red;
                        elmensaje.Text = "Error al Eliminar el Registro: " + sMensaje.ToUpper();*/

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : Error al Eliminar el Registro Ins", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : Error al Eliminar el Registro Ins");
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
                    /*OKMessageBox1.ShowMessage("Error al Eliminar el Registro: " + sError);
                    elmensaje.ForeColor = System.Drawing.Color.Red;
                    elmensaje.Text = "Error al Eliminar el Registro: " + sError.ToUpper();*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Eliminar el Registro Ins", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Eliminar el Registro Ins");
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
                /*OKMessageBox1.ShowMessage("Error al Eliminar el Registro: " + sError + sPVError);
                elmensaje.ForeColor = System.Drawing.Color.Red;
                elmensaje.Text = "Error al Eliminar el Registro: " + sError + sPVError;*/

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Eliminar el Registro Ins", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Eliminar el Registro Ins");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            dtransaccion.dsInteres.Rows.RemoveAt(rowNum);
            ViewState["infofact"] = dtransaccion;
            grdInteres.DataSource = dtransaccion.dsInteres;
            grdInteres.DataBind();
        }
    }

    protected void grdCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            ////////////////////////////////////////////
            for (int i = 0; i < grdCuentas.Rows.Count; i++)
            {
                grdCuentas.Rows[i].BackColor = System.Drawing.Color.White;
            }
            int rowNum = int.Parse(e.CommandArgument.ToString());
            grdCuentas.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
            ////////////////////////////////////////////
            GridViewRow row = grdCuentas.Rows[rowNum];

            string ciCod = row.Cells[0].Text;
            string dIni = row.Cells[2].Text;
            string dFin = row.Cells[3].Text;
            string coloca = row.Cells[4].Text;
            ////////////////////////////////////////////
            dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string codInst = lblCodInst.Text;
            string Accion = "ELIMINAR";
            string sMensaje = "";
            string CodInstitu = "";

            bool r = (new clsInversiones(objGen)).EliminarInstitucionesCuentas(codInst, Accion, ((objUsario)Session["usuarios"]).SCodigoEmp, ciCod, dIni, dFin, coloca, out sMensaje, out sPVError, out sError, out CodInstitu);
            if (r)
            {
                if (sError.Trim().Length == 0)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Registro Eliminado Correctamente");
                        cargar_inicio();
                        elmensaje.ForeColor = System.Drawing.Color.Green;
                        elmensaje.Text = sMensaje.ToUpper();

                    }
                    else
                    {
                        /*OKMessageBox1.ShowMessage("Error al Elimanar el Registro: " + sPVError);
                        elmensaje.ForeColor = System.Drawing.Color.Red;
                        elmensaje.Text = "Error al Eliminar el Registro: " + sMensaje.ToUpper();*/

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : Error al Eliminar el Registro Ins. Cta", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : Error al Eliminar el Registro Ins. Cta");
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
                    /*OKMessageBox1.ShowMessage("Error al Eliminar el Registro: " + sError);
                    elmensaje.ForeColor = System.Drawing.Color.Red;
                    elmensaje.Text = "Error al Eliminar el Registro: " + sError.ToUpper();*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Eliminar el Registro Ins. Cta", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Eliminar el Registro Ins. Cta");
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
                /*OKMessageBox1.ShowMessage("Error al Eliminar el Registro: " + sError + sPVError);
                elmensaje.ForeColor = System.Drawing.Color.Red;
                elmensaje.Text = "Error al Eliminar el Registro: " + sError + sPVError;*/

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Error al Eliminar el Registro Ins. Cta", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Error al Eliminar el Registro Ins. Cta");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            dtransaccion.dsCtas.Rows.RemoveAt(rowNum);
            ViewState["infofact"] = dtransaccion;
            grdCuentas.DataSource = dtransaccion.dsCtas;
            grdCuentas.DataBind();
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        cargar_inicio();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea Grabar este Registro?");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea Eliminar este Registro?");
    }

    protected void btnAgregarCtaOrigen_Click(object sender, EventArgs e)
    {
        string codOr = txtCodCtaOrg.Text;
        string cta = txtCta.Text;
        string orgDes = txtOrgDes.Text;

        dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];

        dtransaccion.dsOrigen.Rows.Add("0", codOr, cta, orgDes);
        ViewState["infofact"] = dtransaccion;
        grdOrigen.DataSource = dtransaccion.dsOrigen;
        grdOrigen.DataBind();
        txtCta.Text = "";
    }

    protected void btnAgregarIntProvInt_Click(object sender, EventArgs e)
    {
        string codInv = txtCodProvInt.Text;
        string codInvDescr = ddlProvInt.SelectedItem.ToString();
        string tipo = ddlTipo.SelectedValue.ToString();
        string ctaCont = TxtCtaContable.Text;

        dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];

        dtransaccion.dsInteres.Rows.Add(codInv, codInvDescr, tipo, ctaCont);
        ViewState["infofact"] = dtransaccion;
        grdInteres.DataSource = dtransaccion.dsInteres;
        grdInteres.DataBind();
    }

    protected void btnCtaMaduracion_Click(object sender, EventArgs e)
    {
        string codcatInv = txtCodCatInv.Text;
        string catInvDescr = ddlCatInversion.SelectedItem.ToString();
        string diasI = txtDiasIni.Text;
        string diasF = txtDiasFin.Text;
        string cccoloca = TxtCCcoloca.Text;
        string cccolocadescrip = ddlCCDescrip.SelectedItem.ToString();

        dtTransaccion dtransaccion = (dtTransaccion)ViewState["infofact"];

        dtransaccion.dsCtas.Rows.Add(codcatInv, catInvDescr, diasI, diasF, cccoloca, cccolocadescrip);
        ViewState["infofact"] = dtransaccion;
        grdCuentas.DataSource = dtransaccion.dsCtas;
        grdCuentas.DataBind();

        txtDiasIni.Text = "";
        txtDiasFin.Text = "";
    }
}