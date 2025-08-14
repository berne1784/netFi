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

public partial class Nomina_NomDetRubTipoRol : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "DETALLE_RUB_TIP_ROL";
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

            ListRubos(out sMensaje, out sEtiqueta);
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

    public void ListRubos(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet ds = (new clsNomina(objGen)).P_LST_RUBROS("1", objUse.SCodigoEmp, "", out sError);
            if (sError.Length == 0)
            {
                grdRubros.DataSource = ds.Tables[0];
                grdRubros.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO RUBROS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTADO RUBROS";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }

    public void ListadoNomdetTipRubro(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaNomDetalleRubTip(lblCodigoTipoRol.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[1].Rows[0][0].ToString() == "ok")
                {
                    grdNomDetalleRubTipRol.DataSource = ds.Tables[0];
                    grdNomDetalleRubTipRol.DataBind();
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

    public void OrdenarDetalleRubro(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).OrdenDetalleRubros(lblCodigoTipoRol.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,ddlOrdenar.SelectedValue, out sError);

            if (sError.Length == 0)
            {
                if (ds.Tables[1].Rows[0][0].ToString() == "ok")
                {
                    grdNomDetalleRubTipRol.DataSource = ds.Tables[0];
                    grdNomDetalleRubTipRol.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA ORDENADA";
                    sMensaje = ds.Tables[1].Rows[0][0].ToString();
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA ORDENADA";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA ORDENADA";
            sMensaje = "" + ex;
        }
    }

    public void GuardarNomDetRub(string sTipoRol, string sRubCodigo, string sOrdenCalculo, string sImprime, string sOrdenImprime, string sSolicitud, out string sMensajeError, out string sMensajeOut, out string sEtiqueta)
    {
        string sPv_Error, sMensaje;

        sEtiqueta = "";
        sMensajeOut = "";
        sMensajeError = "";

        try
        {
            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarNomDetalleRubTipRol(sTipoRol,sRubCodigo,sOrdenCalculo,sImprime,sOrdenImprime,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina,sSolicitud,
                                                                                              out sMensaje, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeOut = sMensaje;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR NOM. DET. RUBRO";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR BD : GUARDAR NOM. DET. RUBRO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GUARDAR NOM. DET. RUBRO";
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

    public void selectOpcionEnabled(GridView grd, string schk, System.Drawing.Color c, out string Error)
    {
        try
        {
            Error = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    grd.Rows[i].BackColor = c;
                    ((TextBox)grd.Rows[i].FindControl("txtOrdenImprimeGRDNOMDETRUBTIPROL")).Enabled = true;
                    ((TextBox)grd.Rows[i].FindControl("txtImprimeGRDNOMDETRUBTIPROL")).Enabled = true;
                    ((TextBox)grd.Rows[i].FindControl("txtOrdenCalculoGRDNOMDETRUBTIPROL")).Enabled = true;
                }
                else
                {
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
                    ((TextBox)grd.Rows[i].FindControl("txtOrdenImprimeGRDNOMDETRUBTIPROL")).Enabled = false;
                    ((TextBox)grd.Rows[i].FindControl("txtImprimeGRDNOMDETRUBTIPROL")).Enabled = false;
                    ((TextBox)grd.Rows[i].FindControl("txtOrdenCalculoGRDNOMDETRUBTIPROL")).Enabled = false;
                }
            }
        }
        catch (Exception ex)
        {
            Error = "Exception : SELCCIONAR OPCIONES ENABLED <br>" + ex;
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

    public void ValidaObsSeleccionado(GridView grd,string schk, string sOrdCal,string sOrdImp,out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked &&
                    (((TextBox)grd.Rows[i].FindControl("" + sOrdCal + "")).Text.Length == 0 ||
                    ((TextBox)grd.Rows[i].FindControl("" + sOrdImp + "")).Text.Length == 0))
                {
                    val = "0";
                    grd.Rows[i].BackColor = System.Drawing.Color.Red;
                }
                else
                {
                    if(((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                        grd.Rows[i].BackColor = System.Drawing.Color.Yellow;
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : VALIDAR OBS. SELECCIONADA <br>" + ex;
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

                ListadoNomdetTipRubro(out sMensajeLista, out sEtiquetaLista);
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPO ROL ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdRubros, "chkSelecciona", c, out Error);
        chkSeleccionarTodos.Checked = false;
        if (Error.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELCCIONAR OPCIONES RUBROS", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELCCIONAR OPCIONES RUBROS");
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
        selectOpcion(grdNomDetalleRubTipRol, "chkSeleccionaTR", c, out Error);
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

    protected void chkEdita_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcionEnabled(grdNomDetalleRubTipRol, "chkEdita", c, out Error);
        chkSeleccionaTodosEli.Checked = false;
        if (Error.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES TIPO EMPLEADO EDITA", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES TIPO EMPLEADO EDITA");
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
        Seleccionar(grdNomDetalleRubTipRol, "chkSeleccionaTR", chkSeleccionaTodosEli, c, out Error2);
        if (Error2.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES TODO HOM DET. RUB.", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES TODO HOM DET. RUB.");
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
        Seleccionar(grdRubros, "chkSelecciona", chkSeleccionarTodos, c, out Error2);
        if (Error2.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR TODO RUBROS", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR TODO RUBROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        OrdenarDetalleRubro(out sMensajeError, out sEtiqueta);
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

    protected void btnGuardarDatos_Click(object sender, EventArgs e)
    {
        string val, Error1, sMensajeError, sMensaje, sEtiqueta, sMensajeLista, sEtiquetaLista, sVal, sErrorTxt;
        string sMensajeR, sEtiquetaR;
        if (lblCodigoTipoRol.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un ROL...");
            return;
        }

        ValidaOpcionesSeleccionados(grdRubros, "chkSelecciona", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val != "1")
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun Rubro...");
                return;
            }
        }
        else
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONA RUBROS", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONA RUBROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        ValidaObsSeleccionado(grdRubros, "chkSelecciona", "txtOrdenCalculoGRDRUBROS", "txtOrdenImprimeGRDRUBROS", out sVal, out sErrorTxt);
        if (sErrorTxt.Length == 0)
        {
            if (sVal == "0")
            {
                OKMessageBox1.ShowMessage("Varificar la Información antes de Guardar...");
                return;
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VERIFICA DATOS TXT", sErrorTxt, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VERIFICA DATOS TXT");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


        for (int i = 0; i < grdRubros.Rows.Count; i++)
        {
            if (((CheckBox)grdRubros.Rows[i].FindControl("chkSelecciona")).Checked == true)
            {
                GuardarNomDetRub(lblCodigoTipoRol.Text,
                                 ((Label)grdRubros.Rows[i].FindControl("lblCodigoRubGRDRUBROS")).Text,
                                 ((TextBox)grdRubros.Rows[i].FindControl("txtOrdenCalculoGRDRUBROS")).Text,
                                 ((DropDownList)grdRubros.Rows[i].FindControl("ddlImprimeGRDRUBROS")).SelectedValue,
                                 ((TextBox)grdRubros.Rows[i].FindControl("txtOrdenImprimeGRDRUBROS")).Text, "GRABAR",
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

        ListadoNomdetTipRubro(out sMensajeLista, out sEtiquetaLista);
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

        ListRubos(out sMensajeR, out sEtiquetaR);
        if (sMensajeR.Length != 0)
        {
        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetaR, sMensajeR, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetaR);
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

        ValidaOpcionesSeleccionados(grdNomDetalleRubTipRol, "chkSeleccionaTR", out val, out Error1);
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONA NOM DET.RUB.", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONA NOM DET.RUB.");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        for (int i = 0; i < grdNomDetalleRubTipRol.Rows.Count; i++)
        {
            if (((CheckBox)grdNomDetalleRubTipRol.Rows[i].FindControl("chkSeleccionaTR")).Checked == true)
            {
                GuardarNomDetRub(((Label)grdNomDetalleRubTipRol.Rows[i].FindControl("lblTipoRolGRDNOMDETRUBTIPROL")).Text,
                                 ((Label)grdNomDetalleRubTipRol.Rows[i].FindControl("lblRubroCodigoGRDNOMDETRUBTIPROL")).Text,
                                 ((TextBox)grdNomDetalleRubTipRol.Rows[i].FindControl("txtOrdenCalculoGRDNOMDETRUBTIPROL")).Text,
                                 ((TextBox)grdNomDetalleRubTipRol.Rows[i].FindControl("txtImprimeGRDNOMDETRUBTIPROL")).Text,
                                 ((TextBox)grdNomDetalleRubTipRol.Rows[i].FindControl("txtOrdenImprimeGRDNOMDETRUBTIPROL")).Text, "ELIMINAR",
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

        ListadoNomdetTipRubro(out sMensajeLista, out sEtiquetaLista);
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

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sMensaje, sEtiqueta;
        string sMensajeLista, sEtiquetaLista, val, Error1;

        ValidaOpcionesSeleccionados(grdNomDetalleRubTipRol, "chkEdita", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val != "1")
            {
                OKMessageBox1.ShowMessage("No se ha selccionado ningun Registro para la Actualización...");
                return;
            }
        }
        else
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONA NOM DET. RUB.", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONA NOM DET. RUB.");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        for (int i = 0; i < grdNomDetalleRubTipRol.Rows.Count; i++)
        {
            if (((CheckBox)grdNomDetalleRubTipRol.Rows[i].FindControl("chkEdita")).Checked == true)
            {
                GuardarNomDetRub(((Label)grdNomDetalleRubTipRol.Rows[i].FindControl("lblTipoRolGRDNOMDETRUBTIPROL")).Text,
                                 ((Label)grdNomDetalleRubTipRol.Rows[i].FindControl("lblRubroCodigoGRDNOMDETRUBTIPROL")).Text,
                                 ((TextBox)grdNomDetalleRubTipRol.Rows[i].FindControl("txtOrdenCalculoGRDNOMDETRUBTIPROL")).Text,
                                 ((TextBox)grdNomDetalleRubTipRol.Rows[i].FindControl("txtImprimeGRDNOMDETRUBTIPROL")).Text,
                                 ((TextBox)grdNomDetalleRubTipRol.Rows[i].FindControl("txtOrdenImprimeGRDNOMDETRUBTIPROL")).Text, "MODIFICAR",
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

        ListadoNomdetTipRubro(out sMensajeLista, out sEtiquetaLista);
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