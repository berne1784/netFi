using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosMantenimiento;
using System.Diagnostics;
using CapaDeValidacion;
using CapaWebServicesREGCIVIL;
using System.IO;
using CapaDeDatosCaja;
using System.Collections.Generic;

public partial class Mantenimiento_SociosNoAceptados : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B42";
    clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);
        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_Ok3ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {

            rblTipoBusqueda_SelectedIndexChanged(null, null);
            ddlUsuario_SelectedIndexChanged(null, null);
            cargarCmbUsuarios();

            txtFechaFactInicio.Text = Convert.ToDateTime(System.DateTime.Today.ToString()).ToString("dd/MM/yyyy");
            txtFechaFactFinal.Text = Convert.ToDateTime(System.DateTime.Today.ToString()).ToString("dd/MM/yyyy");


            //if (((objUsario)Session["usuarios"]).SCodigoRol != "DIR_NEG" )//|| ((objUsario)Session["usuarios"]).SCodigoRol != "ASIS_NEG")
            //{
            //    TabPanel4.Visible = false;
            //}
            if ((((objUsario)Session["usuarios"]).SCodigoRol == "DIR_NEG") || (((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_NEG") || (((objUsario)Session["usuarios"]).SCodigoRol == "COOR_NEG") || (((objUsario)Session["usuarios"]).SCodigoRol == "JEF_CRED") || (((objUsario)Session["usuarios"]).SCodigoRol == "JEF_CAPT"))
            {
                TabPanel4.Visible = true;
            }
            else
            {
                TabPanel4.Visible = false;
            }
        }
    }

    private void omb_Ok3ButtonPressed(object sender, EventArgs args)
    {
        TabContainer1.ActiveTabIndex = 2;

        rbGSTTipoBusquedaSocio.SelectedValue = "ID";
        ///cedula
        if(ddlFiltroBusqueda.SelectedValue=="1")
        {
            txtGSTNombreId.Text = txtId.Text;
            btnGSTBuscar_Click(null,null);
        }
        ///pasaporte
        if (ddlFiltroBusqueda.SelectedValue == "3")
        {
            txtGSTNombreId.Text = txtPasaporte.Text;
            btnGSTBuscar_Click(null, null);
        }
        ////ruc
        if (ddlFiltroBusqueda.SelectedValue == "4")
        {
            txtGSTNombreId.Text = txtRuc.Text;
            btnGSTBuscar_Click(null, null);
        }

        txtFechaGestion.Text = Convert.ToDateTime(System.DateTime.Today.ToString()).ToString("dd/MM/yyyy");

        txtFechaNegociacion.Text = Convert.ToDateTime(System.DateTime.Today.ToString()).ToString("dd/MM/yyyy");
    }

    private void omb_OkButtonPressed(object sender, EventArgs args)
    {
        txtId.Focus();
    }

    void Nuevo()
    {
        rbSocioNO.Checked = true;
        txtApellidos.Text = null;
        txtNombres.Text = null;
        txtObservaciones.Text = null;
        txtTelefono.Text = null;
        txtDireccion.Text = null;
        txtCapital.Text = null;
        txtPlazoDias.Text = null;
        txtTasa.Text = null;
        txtFechaNegociacion.Text = null;
        //ddlAhoCreditoInv.SelectedIndex = 0;
        txtRuc.Text = null;
        txtNombEmpresa.Text = null;
    }
    void Guardar()
    {

        string spverr, sError, sPv_Error, sMensajeError, sEtiqueta;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        //*****************VALIDA IDENTIFICACION
        #region   
        if (ddlFiltroBusqueda.SelectedValue != "3")
        {
            if (txtId.Text.Trim().Length <= 10)
            {

                try
                {
                    bool b = (new clsMantenimiento(objGen)).ValidaRUC_ID(txtId.Text, out spverr, out sError);

                    if (spverr.Trim().Length != 0)
                    {
                        OKMessageBox1.ShowMessage(spverr);

                        return;
                    }

                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError);

                        return;
                    }

                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : VALIDA IDENTIFICACIÓN CEDULA");

                    return;
                }
            }
            else
            {
                try
                {
                    //VALIDA RUC
                    bool b = (new clsMantenimiento(objGen)).ValidaRUC_ID(txtId.Text, out spverr, out sError);

                    if (spverr.Trim().Length != 0)
                    {
                        OKMessageBox1.ShowMessage(spverr);

                        return;
                    }

                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError);

                        return;
                    }

                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : VALIDA IDENTIFICACIÓN RUC");

                    return;
                }
            }
            //*********************FIN VALIDA IDENTIFICACION
        }
        #endregion

        if (ddlFiltroBusqueda.SelectedItem.Text == "NOMBRES")
        {
            txtId.Text = txtIdFiltroNombre.Text;
        }

        if (ddlFiltroBusqueda.SelectedItem.Text == "PASAPORTE")
        {
            txtId.Text = txtPasaporte.Text;
        }

        try
        {           
            string fecha = Convert.ToDateTime(System.DateTime.Today.ToString()).ToString("dd/MM/yyyy");

            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarSocioNodeseados(txtId.Text, txtApellidos.Text, txtNombres.Text,txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                               ((objUsario)Session["usuarios"]).SCodigoUser, fecha, txtTelefono.Text, obtenerImagen(), 
                                                                                               txtNombEmpresa.Text, "GRABAR",/*lblAccion.Text,*/ out sPv_Error,out sError))
            {                
                if (sError.Length == 0)
                {
                    if (sPv_Error.Length == 0)
                    {
                        if (lblAccion.Text == "GRABAR")
                        {
                            OKMessageBox1.ShowMessage("Se Guardo Exitosamente...");
                            ListarSociosNodeseados("ID",txtId.Text, false, out sMensajeError, out sEtiqueta);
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
                            Nuevo();
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("Registro eliminado Exitosamente...");
                            ListarSociosNodeseados("ID", txtId.Text, false, out sMensajeError, out sEtiqueta);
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
                            Nuevo();
                        }
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : " + lblAccion.Text + "LA INFORMACION", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : " + lblAccion.Text + "LA INFORMACION");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : " + lblAccion.Text + "LA INFORMACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : " + lblAccion.Text + "LA INFORMACION");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : " + lblAccion.Text + "LA INFORMACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : " + lblAccion.Text + "LA INFORMACION");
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
            //OKMessageBox1.ShowMessage("" + ex ,"Exception : " + lblAccion.Text + "LA INFORMACION");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : " + lblAccion.Text + "LA INFORMACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : " + lblAccion.Text + "LA INFORMACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarSociosNodeseados(string sTipoBusqueda, string sFiltro, bool busModal, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sPV_Error, sError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsMantenimiento((objGeneral)Session["servidor"])).ListarSociosNoDeseados(sTipoBusqueda,sFiltro,"01/01/2000","01/01/2000",out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if(busModal)
                    {
                        grdGSTBusqueda.DataSource = dt.Tables[0];
                        grdGSTBusqueda.DataBind();
                    }
                    else
                    {
                        grdSociosNoAceptados.DataSource = dt.Tables[0];
                        grdSociosNoAceptados.DataBind();
                    }                    
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA POSIBLES SOCIOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA POSIBLES SOCIOS";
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

            sEtiqueta = "Exception : LISTA POSIBLES SOCIOS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la informacion..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    
    void ListarTransaccGestiones(string sTipoBusqueda, string sFiltro, bool busModal, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sPV_Error, sError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            if (rbGSTTipoBuscaGestion.SelectedValue == "USU")
            {
                sFiltro = ddlUsrTransGestiones.SelectedValue;
            }

            if (rbGSTTipoBuscaGestion.SelectedValue == "TO")
            {
                sFiltro = ddlTipoOpTransGestion.SelectedItem.Text;
            }

            if (rbGSTTipoBuscaGestion.SelectedValue == "FE")
            {
                sFiltro = ddlTipoOpTransGestion.SelectedItem.Text;
            }

            DataSet dt = (new clsMantenimiento((objGeneral)Session["servidor"])).ListarTransaccGestiones(sTipoBusqueda, sFiltro, txtFechaFactInicio.Text, txtFechaFactFinal.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (busModal)
                    {
                        grdTransacGestiones.DataSource = dt.Tables[0];
                        grdTransacGestiones.DataBind();
                    }
                    else
                    {
                        grdTransacGestiones.DataSource = dt.Tables[0];
                        grdTransacGestiones.DataBind();
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA POSIBLES SOCIOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA POSIBLES SOCIOS";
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

            sEtiqueta = "Exception : LISTA GESTIóN POSIBLES SOCIOS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la informacion..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }

    }
    void cargarCmbUsuarios()
    {
        try
        {
            string sError = "";
            string sql = "select codigo_usuario codigo, usu_apellidos || ' ' || usu_nombres nombre from sifv_usuarios_sistema order by usu_apellidos";

            var objGen = (objGeneral) Session["servidor"];
            DataSet ds = (new clsInformacion(objGen)).CargarDatosSql(sql, out sError);

            if(sError.Length == 0)
            {
                ddlUsuario.DataValueField = "codigo";
                ddlUsuario.DataTextField = "nombre";

                ddlUsuario.DataSource = ds.Tables[0];
                ddlUsuario.DataBind();

                ddlUsrTransGestiones.DataValueField = "codigo";
                ddlUsrTransGestiones.DataTextField = "nombre";
                ddlUsrTransGestiones.DataSource = ds.Tables[0];
                ddlUsrTransGestiones.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER USUARIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            string message = "Ha ocurrido un error al momento de cargar los usuarios" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName; ;
            string caption = "Exception : CARGA DE USUARIOS<br>";
            //OKMessageBox1.ShowMessage(message, caption);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", caption, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, caption);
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
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        Guardar();
        omb_NO1ButtonPressed(null, null);
    }

    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        txtId.Text = null;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        string MensajeValidacion = "";
        if(ValidarCamposIngresoInfo(out MensajeValidacion))
        {
            OKMessageBox1.ShowMessage("prueba de validacion de campos");
            lblAccion.Text = "GRABAR";
            Guardar();
            btnGuardar.Enabled = false;
        }
        else
        {
            OKMessageBox1.ShowMessage(MensajeValidacion);
        }

    }

    private byte[] obtenerImagen()
    {
        if(FileUpload1.HasFile)
        {
            using (BinaryReader reader1 = new BinaryReader(FileUpload1.PostedFile.InputStream))
            {
                byte[] image1 = reader1.ReadBytes(FileUpload1.PostedFile.ContentLength);
                return image1;
            }
        }

        return null;
    }

    protected void grdSociosNoAceptados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdSociosNoAceptados.Rows.Count; i++)
                    grdSociosNoAceptados.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                txtId.Text = ((Label)grdSociosNoAceptados.Rows[rowNum].FindControl("lblCodIDGRD")).Text;

                grdSociosNoAceptados.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                if (txtId.Text.Length != 0)
                {
                    SINOMessageBox1.ShowMessage("¿Esta seguro de Eliminar el Registro?");
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe el Numero de Indentificación...");
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOCIOS NO ACPTADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SOCIOS NO ACEPTADOS");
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

    protected void grdSociosNoAceptados_RowCreated(object sender, GridViewRowEventArgs e)
    {
        System.Drawing.Color C;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.RowState == DataControlRowState.Alternate)
            {
                C = grdSociosNoAceptados.AlternatingRowStyle.BackColor;

                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor ='#FFFF00';");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor ='#FFFFFF';");
            }
            else
            {
                C = grdSociosNoAceptados.RowStyle.BackColor;

                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor ='#FFFF00';");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor ='#FFFFFF';");
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblEtiquetaNomID.Text = "Identificación";
        /*TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
        txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();
        txtNombreId.Text = null;
        txtNombreId.Enabled = false;
        pnlFechas.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "NOM")
        {
            txtNombreId.Enabled = true;
            lblEtiquetaNomID.Text = "Nombre";
        }

        if (rblTipoBusqueda.SelectedValue == "FE")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "ID")
        {
            txtNombreId.Enabled = true;
            lblEtiquetaNomID.Text = "Identificación";
        }*/

        if (rblTipoBusqueda.SelectedValue == "USU")
        {
            txtNombreId.Enabled = false;
            ddlUsuario.Enabled = true;
            ddlTipoOperacion.Enabled = false;
        }

        if (rblTipoBusqueda.SelectedValue == "TO")
        {
            txtNombreId.Enabled = false;
            ddlUsuario.Enabled = false;
            ddlTipoOperacion.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "ID")
        {
            txtNombreId.Enabled = true;
            ddlUsuario.Enabled = false;
            ddlTipoOperacion.Enabled = false;
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        /*string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
            return;
        }*/

        if(rblTipoBusqueda.SelectedValue == "ID")
        {
            ListarSociosNodeseados(rblTipoBusqueda.SelectedValue, txtNombreId.Text, false, out sMensajeError, out sEtiqueta);
        }
        else if(rblTipoBusqueda.SelectedValue == "TO")
        {
            ListarSociosNodeseados(rblTipoBusqueda.SelectedValue, ddlTipoOperacion.SelectedValue, false, out sMensajeError, out sEtiqueta);
        }
        else
        {
            ListarSociosNodeseados(rblTipoBusqueda.SelectedValue, ddlUsuario.SelectedValue, false, out sMensajeError, out sEtiqueta);
        }
        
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

    protected void txtId_TextChanged(object sender, EventArgs e)
    {
        
        btnGuardar.Enabled = true;
        Nuevo();
        var obj = (objGeneral)Session["servidor"];

        string sMensajeError, sEtiqueta, spverr;

        #region   
        if (ddlFiltroBusqueda.SelectedValue != "3")
        {
            if (txtId.Text.Trim().Length <= 10)
            {

                try
                {
                    bool b = (new clsMantenimiento(obj)).ValidaRUC_ID(txtId.Text, out spverr, out sError);

                    if (spverr.Trim().Length != 0)
                    {
                        OKMessageBox1.ShowMessage(spverr);

                        return;
                    }

                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError);

                        return;
                    }

                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : VALIDA IDENTIFICACIÓN CEDULA");

                    return;
                }
            }
            else
            {
                try
                {
                    //VALIDA RUC
                    bool b = (new clsMantenimiento(obj)).ValidaRUC_ID(txtId.Text, out spverr, out sError);

                    if (spverr.Trim().Length != 0)
                    {
                        OKMessageBox1.ShowMessage(spverr);

                        return;
                    }

                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError);

                        return;
                    }

                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : VALIDA IDENTIFICACIÓN RUC");

                    return;
                }
            }
        }

        //*********************FIN VALIDA IDENTIFICACION
        #endregion

        if (txtId.Text.Trim().Length == 0)
        {
            OKMessageBox2.ShowMessage("Tiene que ingresar un numero de cedula valido.");
            txtId.Text = "";
            return;
        }

        if (txtId.Text.Trim().Length >10  || txtId.Text.Trim().Length < 10 )
        {
            OKMessageBox2.ShowMessage("Tiene que ingresar 10 caracteres númericos para la cedula");
            txtId.Text = "";
            return;
        }

        // Consulta si ya existe posible socio
        #region
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];

            string sMensaje, sPVError, sError, sMensajeExiste, sUsuAsignado, sUsuNombre;
                bool existe = (new clsMantenimiento(obj)).VerificarExistenciaPosibleSocio(txtId.Text, out sMensaje, out sPVError, out sError);

            if (existe)
            {
                r2d2 rd = new r2d2();
                //if (sMensaje == "ESTA PERSONA YA FUE INGRESADA^^" && existe)
                //{
                //    sMensajeExiste = "ESTA PERSONA YA FUE INGRESADA";
                //    sUsuAsignado = "";
                //    sUsuNombre   = "";
                //}
                //else
                //{
                List<string> L = rd.sith(sMensaje);
                sMensajeExiste = L[0].ToString();
                sUsuAsignado = L[1].ToString();
                lblUsrAsignado.Text = L[1].ToString();
                sUsuNombre = L[2].ToString();
                lblUsuNombre.Text = L[2].ToString();
                //}


                //if (sUsuAsignado != objUse.SCodigoUser)
                //{
                if (sUsuAsignado != "00" && sUsuNombre != "NO HAY GESTIONES")
                {
                    if (sUsuAsignado == objUse.SCodigoUser)
                    {
                        TabPanel3.Visible = true;

                        if (sPVError.Length > 0)
                        {
                            OKMessageBox1.ShowMessage("" + sPVError);
                            return;
                        }

                        if (sMensaje.Length > 0)
                        {
                            //OKMessageBox1.ShowMessage(sMensaje);
                            OKMessageBox3.ShowMessage(sMensajeExiste + " Puede realizar las Gestiones..");
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Hay un proceso existente con el usuario: '" + sUsuNombre + "' No puede continuar..");
                        return;
                    }
                }
                else
                {

                    if (sMensaje.Length > 0)
                    {
                        //OKMessageBox1.ShowMessage(sMensaje);
                        OKMessageBox3.ShowMessage(sMensajeExiste + " Puede realizar las Gestiones..");
                        return;
                    }
                }


                //}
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

            string message = "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName; ;
            string caption = "Exception : CONSULTA POSIBLE SOCIO <br>";
            OKMessageBox1.ShowMessage(message, caption);
            return;
        }
        #endregion

        // Consulta si es socio
        #region
        bool existeSocio = verificarExistenciaSocio(txtId.Text, out sMensajeError, out sEtiqueta);
        rbSocioSI.Checked = existeSocio;
        rbSocioNO.Checked = !existeSocio;
        if(sMensajeError.Length > 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
        #endregion

        try
        {            
            string sExiste, sMensaje, sPVError, sError;
            DataSet dsConsulta = (new clsRegistroCivilProcedimientos(obj)).ConsultaDatos(txtId.Text, out sExiste, out sMensaje, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    if (sExiste == "S")
                    {
                        // Cargar datos de la base                        
                        CargarDatosRegistroCivil(txtId.Text, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Trim().Length > 0)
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
                    else
                    {
                        // consultar registro civil
                        //ConsultaRegistroCivil();
                        string sErrorCapa;
                        //ConsultaRegistroCivil(out sErrorCapa);

                        //if (sErrorCapa.Length != 0)
                        //{
                        OKMessageBox1.ShowMessage("Se tiene que realizar un ingreso manual ... ");
                        txtApellidos.Enabled = true;
                        txtNombres.Enabled = true;
                        txtApellidos.Focus();
                        //}
                        //if (sErrorCapa.Trim() == "No es posible conectar con el servidor remoto")
                        //{
                        //    txtApellidos.Enabled = true;
                        //    txtNombres.Enabled = true;
                        //    txtApellidos.Focus();
                        //}
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : OBTENER DATOS SOCIO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : OBTENER DATOS SOCIO");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            string message = "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName; ;
            string caption = "Exception : CONSULTA REGISTRO CIVIL<br>";
           // OKMessageBox1.ShowMessage(message, caption);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", caption, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, caption);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private bool verificarExistenciaSocio(string id, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            var obj = (objGeneral)Session["servidor"];
            //string sql = "select * from socios where mcli_numero_id = "
            //           + "'" + id.Trim() + "'";
            string sql = "select * from v_datos_socios where mcli_numero_id = "
                         + "'" + id.Trim() + "'";
            DataSet ds = (new clsInformacion(obj)).CargarDatosSql(sql, out sMensajeError);
            if(sMensajeError.Length == 0 && ds.Tables[0].Rows.Count == 0)
            {
                txtSocio.Text = "1";
                return false;
            }

            txtSocio.Text = "1";
            return true;
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            string message = "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName; ;
            string caption = "Exception : VERIFICA EXISTENCIA SOCIO CIVIL<br>";
          //  OKMessageBox1.ShowMessage(message, caption);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", caption, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, caption);
                return true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return false;
            }
            //return true;
        }
    }

    //private void ConsultaRegistroCivil(out string sErrorCapa)
    //{
    //    sErrorCapa = "";
    //    try
    //    {
    //        string sPV_Error, sMensajeError, sEtiqueta;

    //        string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sError, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
    //               sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
    //               sNombrePadre, sNumeroCasa, sProfesion, sSexo;

    //        byte[] sFirma, sFotografia;

    //        DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).DatosAccesoWebservices(out sPV_Error, out sError);

    //        if(sError.Length == 0)
    //        {
    //            if (sPV_Error.Length == 0)
    //            {
    //                if(txtId.Text.Trim().Length == 0)
    //                {
    //                    OKMessageBox1.ShowMessage("Tiene que ingresar un numero de cedula valido.");
    //                    return;
    //                }

    //                ClaseRegistroCIVIL.BusquedaPorCedula(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
    //                                                                ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
    //                                                                ds.Tables[0].Rows[0]["USUARIO"].ToString(),
    //                                                                ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtId.Text,

    //                                                                out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
    //                                                                out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
    //                                                                out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
    //                                                                out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
    //                                                                out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
    //                                                                out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
    //                if (sErrorCapa.Length == 0)
    //                {
    //                    if (sCodigoError == "000")
    //                    {
    //                        if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
    //                                                                                                      txtId.Text, "", sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
    //                                                                                                      sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
    //                                                                                                      sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
    //                                                                                                      out sPV_Error, out sError))
    //                        {
    //                            if (sPV_Error.Length == 0)
    //                            {
    //                                CargarDatosRegistroCivil(txtId.Text, out sMensajeError, out sEtiqueta);
    //                                if (sMensajeError.Length != 0)
    //                                {
    //                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //                                    if (sMensajeErrorAUDI.Length == 0)
    //                                    {
    //                                        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
    //                                        return;
    //                                    }
    //                                    else
    //                                    {
    //                                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                                        return;
    //                                    }
    //                                }
    //                            }
    //                            else
    //                            {
                                   
    //                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //                                if (sMensajeErrorAUDI.Length == 0)
    //                                {
    //                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL");
    //                                    return;
    //                                }
    //                                else
    //                                {
    //                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                                    return;
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
                             
    //                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //                            if (sMensajeErrorAUDI.Length == 0)
    //                            {
    //                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS REGISTRO CIVIL");
    //                                return;
    //                            }
    //                            else
    //                            {
    //                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                                return;
    //                            }
    //                        }
    //                    }
    //                    else
    //                    {
    //                        sErrorCapa = sError;
    //                        return;
    //                        //OKMessageBox1.ShowMessage(sError, "MENSAJE ERROR: REGISTRO CIVIL<br>");
    //                    }
    //                }
    //                else
    //                {
    //                    //OKMessageBox1.ShowMessage(sErrorCapa, "Exception : CAPA clsRegistroCivil<br>");
    //                    return;                   
    //                }
    //            }
    //            else
    //            {
                  
    //                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : OBTENER DATOS ACCESO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //                if (sMensajeErrorAUDI.Length == 0)
    //                {
    //                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : OBTENER DATOS ACCESO");
    //                    return;
    //                }
    //                else
    //                {
    //                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                    return;
    //                }
    //            }
    //        }
    //        else
    //        {
                
    //            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS ACCESO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //            if (sMensajeErrorAUDI.Length == 0)
    //            {
    //                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS ACCESO");
    //                return;
    //            }
    //            else
    //            {
    //                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                return;
    //            }
    //        }
    //    }
    //    catch(Exception ex)
    //    {
    //        StackTrace st = new StackTrace(ex, true);
    //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

    //        string fileName = frame.GetFileName();
    //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
    //        int linea = frame.GetFileLineNumber();
    //        int columna = frame.GetFileColumnNumber();
    //        int codigo = frame.GetHashCode();

    //        string message = "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
    //                                  "Mensaje de Error: " + ex.Message + "<br>" +
    //                                  "Número Línea: " + linea + "<br>" +
    //                                  "Nombre del Archivo: " + fileName; ;
    //        string caption = "Exception : CONSULTA REGISTRO CIVIL<br>";
    //       // OKMessageBox1.ShowMessage(message, caption);
    //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", caption, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //        if (sMensajeErrorAUDI.Length == 0)
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeAUDI, caption);
    //            return;
    //        }
    //        else
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //            return;
    //        }
    //    }
    //}

    private void CargarDatosRegistroCivil(string cedula, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPVError, sError;

        var obj = (objGeneral)Session["servidor"];
        DataSet ds = (new clsRegistroCivilProcedimientos(obj)).CargarDatosRegistroCivil(cedula, out sPVError, out sError);

        if(sError.Length == 0)
        {
            if(sPVError.Length == 0)
            {
                txtApellidos.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                txtNombres.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
                //txtTelefono.Text = ds.Tables[0].Rows[0]["numero_celular"].ToString().Equals("") ? ds.Tables[0].Rows[0]["NUMERO_CELULAR_SOCIO"].ToString() : ds.Tables[0].Rows[0]["numero_celular"].ToString();
                txtDireccion.Text = ds.Tables[0].Rows[0]["CALLE"].ToString();
            }
            else
            {
                Nuevo();
                sEtiqueta = "ERROR : OBTENER DATOS SOCIO<br>";
                sMensajeError = sPVError;
            }
        }
        else
        {
            Nuevo();
            sEtiqueta = "ERROR : OBTENER DATOS SOCIO<br>";
            sMensajeError = sError;
        }
    }



    private bool ValidarCamposIngresoInfo(out string MensajeError)
    {
        MensajeError = "";

        if (ddlFiltroBusqueda.SelectedItem.Text == "PASAPORTE")
        {
            txtId.Text = txtPasaporte.Text;
        }

        if (ddlFiltroBusqueda.SelectedItem.Text == "RUC")
        {
            txtId.Text = txtRuc.Text;
        }

        if (txtId.Text.Trim().Length == 0)
        {
            MensajeError = "La cedula no debe estar vacia";
            return false;
        }

        if(txtApellidos.Text.Trim().Length == 0)
        {
            MensajeError = "Los Apellidos no deben estar vacios";
            return false;
        }

        if (txtApellidos.Text.Trim().Length == 0)
        {
            MensajeError = "Los Nombres no deben estar vacios";
            return false;
        }

        //if (txtTelefono.Text.Trim().Length == 0)
        //{
        //    MensajeError = "El telefono no debe estar vacio";
        //    return false;
        //}

        if (txtDireccion.Text.Trim().Length == 0)
        {
            MensajeError = "La direccion no debe estar vacia";
            return false;
        }

        if (txtObservaciones.Text.Trim().Length == 0)
        {
            MensajeError = "Campo Observaciones no debe estar vacio";
            return false;
        }

        if (ddlTipoOperacionGestion.SelectedValue == "CREDITO" || ddlTipoOperacionGestion.SelectedValue == "INVERSION" || ddlTipoOperacionGestion.SelectedValue == "TCREDITO")
        {
            //if(txtFechaNegociacion.Text.Length == 0)
            //{
            //    MensajeError = "La Fecha no debe estar vacia";
            //    return false;
            //}

            //DateTime fecha = Convert.ToDateTime(txtFechaNegociacion.Text);
            //if(fecha < DateTime.Today)
            //{
            //    MensajeError = "La Fecha debe ser mayor o igual a la fecha actual";
            //    return false;
            //}

            //if(txtCapital.Text.Trim().Length == 0)
            //{
            //    MensajeError = "El Capital no debe estar vacio";
            //    return false;
            //}

            //if (txtPlazoDias.Text.Trim().Length == 0)
            //{
            //    MensajeError = "El Plazo no debe estar vacio";
            //    return false;
            //}

            //if (txtTasa.Text.Trim().Length == 0)
            //{
            //    MensajeError = "La tasa no debe estar vacia";
            //    return false;
            //}

            //try
            //{
            //    if (Convert.ToDecimal(txtCapital.Text) <= 0)
            //    {
            //        MensajeError = "El capital debe ser mayor a cero";
            //        return false;
            //    }

            //    if (Convert.ToDecimal(txtPlazoDias.Text) <= 0)
            //    {
            //        MensajeError = "El plazo debe ser mayor a cero";
            //        return false;
            //    }

            //    if (Convert.ToDecimal(txtTasa.Text) <= 0)
            //    {
            //        MensajeError = "La tasa debe ser mayor a cero";
            //        return false;
            //    }
            //}
            //catch
            //{
            //    MensajeError = "Formato numerico incorrecto";
            //    return false;
            //}
        }
        else
        {
            txtFechaNegociacion.Text = DateTime.Today.ToString("dd/MM/yyyy");
            txtCapital.Text = "0";
            txtPlazoDias.Text = "0";
            txtTasa.Text = "0";

            if (txtObservaciones.Text.Trim().Length == 0)
            {
                MensajeError = "Las observaciones no pueden estar vacias";
                return false;
            }

            if(txtObservaciones.Text.Trim().Length > 250)
            {
                MensajeError = "Las observaciones deben tener un maximo de 250 caracteres";
                return false;
            }
        }

        return true;
    }

    protected void ddlTipoOperacion_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlUsuario_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnBuscarSocioGestion_Click(object sender, EventArgs e)
    {
        ModalPopupExtender7.Show();
    }

    protected void btnGSTBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        ListarSociosNodeseados(rbGSTTipoBusquedaSocio.SelectedValue, txtGSTNombreId.Text, true, out sMensajeError, out sEtiqueta);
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

        ModalPopupExtender7.Show();
    }

    protected void grdGSTBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if(e.CommandName.Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdGSTBusqueda.Rows.Count; i++)
                    grdGSTBusqueda.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                txtPersonaSocio.Text = ((Label)grdGSTBusqueda.Rows[rowNum].FindControl("lblNombresGRD")).Text;
                lblUsrAsignado.Text = ((Label)grdGSTBusqueda.Rows[rowNum].FindControl("lblCodUsuarioGRD")).Text;
                lblUsuNombre.Text = ((Label)grdGSTBusqueda.Rows[rowNum].FindControl("lblNombreUsuarioGRD")).Text;
                string id = ((Label)grdGSTBusqueda.Rows[rowNum].FindControl("lblCodIDGRD")).Text;
                lblGSTNumIdentificacion.Text = id;
                //txtFechaGestion.Text = "";
                txtObservacionGestion.Text = "";

                CargarGrdGestiones(id);                
                grdGSTBusqueda.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;                

                ModalPopupExtender7.Hide();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA");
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

    private void CargarGestionesPersona(string sNumId, out DataSet data, out string numGestion, out string sMensajeError, out string sEtiqueta)
    {
        string sError = "";
        sMensajeError = "";
        sEtiqueta = "";
        numGestion = "";
        data = null;

        try
        {
            var obj = (objGeneral)Session["servidor"];
            data = (new clsMantenimiento(obj)).ListarGestionesPersona(sNumId, out numGestion, out sMensajeError, out sError);

            sMensajeError = sError.Trim().Length == 0 ? sMensajeError : sError;
            sEtiqueta = sError.Trim().Length == 0 ? "MENSAJE BD : CONSULTA GESTIONES<br>" : "ERROR : CONSULTA GESTIONES<br>";
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sMensajeError = "Ha ocurrido un error al momento de cargar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName; ;
            sEtiqueta = "Exception : CONSULTA GESTIONES<br>";
            
        }
    }

    private bool validarCamposGestion(out string MensajeError)
    {
        MensajeError = "";

        if(txtFechaGestion.Text.Length == 0)
        {
            MensajeError = "La fecha no debe estar vacia";
            return false;
        }

        if(Convert.ToDateTime(txtFechaGestion.Text) > DateTime.Today)
        {
            MensajeError = "La fecha no puede ser mayor a la fecha actual";
            return false;
        }

        if(txtObservacionGestion.Text.Trim().Length == 0)
        {
            MensajeError = "La observacion no debe estar vacia";
            return false;
        }

        if(txtNumGestion.Text.Length == 0 || txtPersonaSocio.Text.Trim().Length == 0)
        {
            MensajeError = "Tiene que seleccionar una persona o socio";
            return false;
        }

        //string estado;
        //for(int i=0; i<grdGestiones.Rows.Count; i++)
        //{            
        //    estado = ((DropDownList)grdGestiones.Rows[i].FindControl("ddlEstadoGestion")).SelectedValue;
        //    if (estado == "P")
        //    {
        //        MensajeError = "No se puede realizar una nueva gestion para esta persona porque tiene gestiones pendientes.";
        //        return false;
        //    }
        //}

        return true;
    }

    private void GrabarGestion(string numGestion, string id, string fechaGestion, string tipoGestion, string tipoOperacion, string observacion,
        string estado, string sFechaTentativa, string sCapital, string sPlazo, string sTasa, out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";
        string sError;
        try
        {
            var objGeneral = (objGeneral)Session["servidor"];
            var objUsuarios = (objUsario)Session["usuarios"];

            bool grabar = (new clsMantenimiento(objGeneral)).GrabarGestionPersona(numGestion, id,
                fechaGestion, tipoGestion, tipoOperacion, observacion, objUsuarios.SCodSuc, objUsuarios.SCodigoUser,
                estado, sFechaTentativa, sCapital, sTasa, sPlazo, out sMensajeError, out sError);

            if(grabar)
            {
                if(sMensajeError.Length > 0)
                {
                    sEtiqueta = "MENSAJE_BD : GRABAR GESTIONES<br>";
                }
            }
            else
            {
                sMensajeError = sError;
                sEtiqueta = "ERROR : GRABAR GESTIONES<br>";
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sMensajeError = "Ha ocurrido un error al momento de grabar la Gestion" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName; ;
            sEtiqueta = "Exception : GRABAR GESTIONES<br>";
        }
    }

    protected void btnGrabarGestion_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];

        string sMensajeError = "";
        string sEtiqueta = "";

        if (lblUsrAsignado.Text == objUse.SCodigoUser || lblUsrAsignado.Text.Length == 0)
        {
            if (validarCamposGestion(out sMensajeError))
            {
                GrabarGestion(txtNumGestion.Text, lblGSTNumIdentificacion.Text, txtFechaGestion.Text, ddlTipoGestion.SelectedValue,
                    ddlTipoOperacionGestion.SelectedValue, txtObservacionGestion.Text, "P", txtFechaNegociacion.Text, txtCapital.Text,
                    txtPlazoDias.Text, txtTasa.Text, out sMensajeError, out sEtiqueta);

                if (sMensajeError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Datos grabados exitosamente.");
                    CargarGrdGestiones(lblGSTNumIdentificacion.Text);
                    ddlTipoOperacionGestion_SelectedIndexChanged(null, null);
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
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError);

            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Hay un proceso existente con el usuario: '" + lblUsuNombre.Text + "' No puede Ingresar Gestiones..");
            return;
        }
    }

    private void limpiarCamposGestion()
    {
        txtNumGestion.Text = "";
        txtPersonaSocio.Text = "";
        lblGSTNumIdentificacion.Text = "";
        txtFechaGestion.Text = "";
        txtObservacionGestion.Text = "";

        grdGestiones.DataSource = null;
        grdGestiones.DataBind();
    }

    private void CargarGrdGestiones(string id)
    {
        DataSet ds = null;
        string numGestion, sMensajeError, sEtiqueta;

        CargarGestionesPersona(id, out ds, out numGestion, out sMensajeError, out sEtiqueta);

        if (sMensajeError.Trim().Length > 0)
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

        try
        {
            txtNumGestion.Text = numGestion;
            grdGestiones.DataSource = ds.Tables[0];
            grdGestiones.DataBind();

            for(int i=0; i<ds.Tables[0].Rows.Count; i++)
            {
                if(ds.Tables[0].Rows[i]["estado"].Equals("C"))
                {
                    ((DropDownList)grdGestiones.Rows[i].FindControl("ddlEstadoGestion")).Enabled = false;
                    ((DropDownList)grdGestiones.Rows[i].FindControl("ddlEstadoGestion")).SelectedValue = "C";
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR GESTION PERSONA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR GESTION PERSONA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdGestiones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "grabar")
        {
            try
            {
                for (int i = 0; i < grdGestiones.Rows.Count; i++)
                    grdGestiones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sMensajeError, sEtiqueta;

                string numGestion = ((Label)grdGestiones.Rows[rowNum].FindControl("lblNumGestion")).Text;
                string id = ((Label)grdGestiones.Rows[rowNum].FindControl("lblNumIdGestion")).Text;
                string fechaGestion = ((Label)grdGestiones.Rows[rowNum].FindControl("lblFechaGestion")).Text;
                string tipoGestion = ((Label)grdGestiones.Rows[rowNum].FindControl("lblTipoGestion")).Text;
                string tipoOperacion = ((Label)grdGestiones.Rows[rowNum].FindControl("lblTipoOperacionGestion")).Text;
                string observacion = ((Label)grdGestiones.Rows[rowNum].FindControl("lblObservacinoesGestion")).Text;
                string estado = ((DropDownList)grdGestiones.Rows[rowNum].FindControl("ddlEstadoGestion")).SelectedValue;
                string FechaTentativa = ((Label)grdGestiones.Rows[rowNum].FindControl("lblFechaTentativa")).Text;
                string Capital = ((Label)grdGestiones.Rows[rowNum].FindControl("lblCapital")).Text;
                string Plazo = ((Label)grdGestiones.Rows[rowNum].FindControl("lblPlazo")).Text;
                string Tasa = ((Label)grdGestiones.Rows[rowNum].FindControl("lblTasa")).Text;

                if (!((DropDownList)grdGestiones.Rows[rowNum].FindControl("ddlEstadoGestion")).Enabled)
                {
                    OKMessageBox1.ShowMessage("No se pueden actualizar las gestiones cerradas.");
                }               
                else
                {
                    GrabarGestion(numGestion, id, fechaGestion, tipoGestion, tipoOperacion, observacion, estado, FechaTentativa, Capital, Plazo, Tasa, out sMensajeError, out sEtiqueta);

                    grdGestiones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                    if (sMensajeError.Length > 0)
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
                    else
                    {
                        OKMessageBox1.ShowMessage("Estado actualizado con exito...");
                    }

                    CargarGrdGestiones(id);
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR GESTION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR GESTION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdGestiones.Rows.Count; i++)
                    grdGestiones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdGestiones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtNumGestion.Text = ((Label)grdGestiones.Rows[rowNum].FindControl("lblNumGestion")).Text;
                txtFechaGestion.Text = Convert.ToDateTime(((Label)grdGestiones.Rows[rowNum].FindControl("lblFechaGestion")).Text).ToString("dd/MM/yyyy");
                txtFechaNegociacion.Text = Convert.ToDateTime(((Label)grdGestiones.Rows[rowNum].FindControl("lblFechaTentativa")).Text).ToString("dd/MM/yyyy");
                txtCapital.Text = ((Label)grdGestiones.Rows[rowNum].FindControl("lblCapital")).Text;
                txtPlazoDias.Text = ((Label)grdGestiones.Rows[rowNum].FindControl("lblPlazo")).Text;
                txtTasa.Text = ((Label)grdGestiones.Rows[rowNum].FindControl("lblTasa")).Text;
                txtObservacionGestion.Text = ((Label)grdGestiones.Rows[rowNum].FindControl("lblObservacinoesGestion")).Text;
                //ddlModulos.SelectedValue = ((Label)grdGestiones.Rows[rowNum].FindControl("lblCodModROLGRD")).Text;
                //ddlModulos_SelectedIndexChanged(null, null);
                //txtHoraIni.Text = ((Label)grdGestiones.Rows[rowNum].FindControl("lblHoraIniROLGRD")).Text;
                //txtHoraFin.Text = ((Label)grdGestiones.Rows[rowNum].FindControl("lblHoraFinalROLGRD")).Text;
                txtFechaNegociacion.Enabled = false;
                ibTxtFechaNegociacion.Enabled = false;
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


    }

    protected void ddlFiltroBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlFiltroBusqueda.SelectedValue == "1")
        {
            lblCedula.Visible = true;
            txtId.Visible = true;
            lblNombre.Visible = false;
            lblPasaporte.Visible = false;
            lnkSocio.Style.Add("display", "none");
            txtPasaporte.Visible = false;
            txtIdFiltroNombre.Visible = false;
            lblNombEmpresa.Visible = false;
            txtNombEmpresa.Visible = false;
            txtRuc.Visible = false;
            txtId.Text = "";
            txtNombres.Text = "";
            txtSocio.Text = "";
            txtApellidos.Text = "";
            txtDireccion.Text = "";
            txtPasaporte.Text = "";
            rbSocioSI.Checked = false;
            rbSocioNO.Checked = false;

        }
        if (ddlFiltroBusqueda.SelectedValue == "2")
        {
            lblCedula.Visible = true;
            txtId.Visible = false;
            txtIdFiltroNombre.Visible = true;
            lblNombre.Visible = true;
            lblPasaporte.Visible = false;
            lblRuc.Visible = false;
            lnkSocio.Style.Add("display", "");
            txtPasaporte.Visible = false;
            lblNombEmpresa.Visible = false;
            txtNombEmpresa.Visible = false;
            txtRuc.Visible = false;

            txtId.Text = "";
            txtNombres.Text = "";
            txtSocio.Text = "";
            txtPasaporte.Text = "";
            txtApellidos.Text = "";
            txtDireccion.Text = "";
            rbSocioSI.Checked = false;
            rbSocioNO.Checked = false;

        }
        if (ddlFiltroBusqueda.SelectedValue == "3")
        {
            lblCedula.Visible = false;
            txtId.Visible = false;
            lblNombre.Visible = false;
            lblRuc.Visible = false;
            lblPasaporte.Visible = true;
            lnkSocio.Style.Add("display", "none");
            txtPasaporte.Visible = true;
            txtIdFiltroNombre.Visible = false;
            lblNombEmpresa.Visible = false;
            txtNombEmpresa.Visible = false;
            txtRuc.Visible = false;

            txtId.Text = "";
            txtNombres.Text = "";
            txtSocio.Text = "";
            txtApellidos.Text = "";
            txtDireccion.Text = "";
            txtPasaporte.Text = "";
            rbSocioSI.Checked = false;
            rbSocioNO.Checked = false;
        }

        if (ddlFiltroBusqueda.SelectedValue == "4")
        {
            lblCedula.Visible = false;
            txtId.Visible = false;
            lblNombre.Visible = false;
            lblPasaporte.Visible = false;
            lblRuc.Visible = true;
            txtRuc.Visible = true;
            lnkSocio.Style.Add("display", "none");
            txtIdFiltroNombre.Visible = false;
            lblNombEmpresa.Visible = true;
            txtNombEmpresa.Visible = true;
            txtPasaporte.Visible = false;
            txtId.Text = "";
            txtNombres.Text = "";
            txtSocio.Text = "";
            txtApellidos.Text = "";
            txtDireccion.Text = "";
            txtRuc.Text = "";
            rbSocioSI.Checked = false;
            rbSocioNO.Checked = false;
        }

    }

    protected void txtPasaporte_TextChanged(object sender, EventArgs e)
    {
        string sPV_Error, sError;
        if (txtPasaporte.Text.Trim().Length == 0)
        {
            return;
        }
        try
        {
            string sNombre, sId, OutEsFinanciera, sOUTTipoPoliza, sOUTUsuariosAsesor;
            txtCapital.Text = "";

            //DataSet dt = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select s.*, "
            //                                                                                   + "(select mcli_calle_prin || ' ' || mcli_numerocasa || ' ' || mcli_calle_secu "
            //                                                                                   + "from socios_direcciones "
            //                                                                                   + "where codigo_socio = s.codigo_socio "
            //                                                                                   + "and fecha_ingreso in (select max(fecha_ingreso) from socios_direcciones "
            //                                                                                   + "where codigo_socio = s.codigo_socio "
            //                                                                                   + "and rownum = 1)) direccion "
            //                                                                                   + "from socios s where trim(mcli_numero_id) = '" + txtPasaporte.Text
            //                                                                                   + "' and  trim(codigo_identificacion)='P'", out sError));
            DataSet dt = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select vds.mcli_calle_prin|| ' ' ||vds.mcli_numerocasa|| ' ' ||vds.mcli_calle_secu as direccion " +
                                                                                               "from v_datos_socios vds " +
                                                                                               "where trim(mcli_numero_id) = '" + txtPasaporte.Text + "' " +
                                                                                               "and trim(codigo_identificacion)='P'", out sError));
            if (dt.Tables[0].Rows.Count != 0)
            {
                rbSocioSI.Checked = true;
                rbSocioNO.Checked = false;
            }
            else
            {
                rbSocioSI.Checked = false;
                rbSocioNO.Checked = true;
            }

            try
            {
                string sMensaje, sPVError;
                bool existe = (new clsMantenimiento((objGeneral)Session["servidor"])).VerificarExistenciaPosibleSocio(txtPasaporte.Text, out sMensaje, out sPVError, out sError);
                if (existe)
                {
                    if (sPVError.Length > 0)
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EXISTENCIA SOCIO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EXISTENCIA SOCIO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    if (sMensaje.Length > 0)
                    {
                        txtPasaporte.Text = "";
                        txtApellidos.Enabled = true;
                        txtNombres.Enabled = true;

                        OKMessageBox3.ShowMessage(sMensaje + " Puede realizar las Gestiones.." );
                        //return;
                    }

                }
                else
                {
                    txtApellidos.Enabled = true;
                    txtNombres.Enabled = true;
                    //txtDireccion.Text = dt.Tables[0].Rows[0]["direccion"].ToString();
                    //rbSocioSI.Checked = true;
                    //rbSocioNO.Checked = false;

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

                string message = "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName; ;
                string caption = "Exception : CONSULTA POSIBLE SOCIO <br>";
               // OKMessageBox1.ShowMessage(message, caption);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", caption, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, caption);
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
            txtSocio.Text = "";

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;
        if (txtSocio.Text.Trim().Length == 0)
        {
            return;
        }
        try
        {
            string sNombre,  sId, OutEsFinanciera, sOUTTipoPoliza, sOUTUsuariosAsesor;
            txtCapital.Text = "";
            txtId.Text = txtSocio.Text;

            // Consulta si es socio
            #region
            string sMensajeError, sMensaje, sEtiqueta;
            bool existeSocio = verificarExistenciaSocio(txtId.Text, out sMensajeError, out sEtiqueta);
            rbSocioSI.Checked = existeSocio;
            rbSocioNO.Checked = !existeSocio;
            if (sMensajeError.Length > 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            #endregion

            string sPVError, sMensajeExiste, sUsuAsignado, sUsuNombre;
            bool existe = (new clsMantenimiento((objGeneral)Session["servidor"])).VerificarExistenciaPosibleSocio(txtId.Text, out sMensaje, out sPVError, out sError);


            if (existe)
            {
                objUsario objUse = (objUsario)Session["usuarios"];

                r2d2 rd = new r2d2();
                List<string> L = rd.sith(sMensaje);
                sMensajeExiste = L[0].ToString();
                sUsuAsignado = L[1].ToString();
                lblUsrAsignado.Text = L[1].ToString();
                sUsuNombre = L[2].ToString();
                lblUsuNombre.Text = L[2].ToString();



                //if (sUsuAsignado != objUse.SCodigoUser)
                //{
                if (sUsuAsignado != "00" && sUsuNombre != "NO HAY GESTIONES")
                {
                    if (sUsuAsignado == objUse.SCodigoUser)
                    {
                        if (sPVError.Length > 0)
                        {
                           // OKMessageBox1.ShowMessage("" + sPVError);
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : USUARIO ASIGNADO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : USUARIO ASIGNADO");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }

                        if (sMensaje.Length > 0)
                        {
                            OKMessageBox3.ShowMessage(sMensajeExiste + " Puede realizar las Gestiones..");
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Hay un proceso existente con el usuario: '" + sUsuNombre + "' No puede continuar..");
                        return;
                    }
                }
                else
                {
                    if (sMensaje.Length > 0)
                    {
                        OKMessageBox1.ShowMessage("Hay un proceso existente con el usuario: '" + sUsuNombre + "' No puede continuar..");
                        return;
                    }
                }
                //}
            }
            else
            {
                txtApellidos.Enabled = true;
                txtNombres.Enabled = true;
            }

        }
        catch (Exception ex)
        {
            txtSocio.Text = "";

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void txtSocio_TextChanged(object sender, EventArgs e)
    {

    }

    protected void txtTelefono_TextChanged(object sender, EventArgs e)
    {
        if (txtTelefono.Text.Trim().Length < 9 || txtTelefono.Text.Trim().Length > 10)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar un número de telefono o celular correcto..");
            txtTelefono.Text = "";
            txtTelefono.Focus();

        }
    }

    protected void txtPlazoDias_TextChanged(object sender, EventArgs e)
    {
        string sPV_Error;

        if (ddlTipoOperacionGestion.SelectedValue == "CREDITO")
        {
            txtTasa.Enabled = true;
        }
        else
        {
            
            System.Collections.ArrayList arr = new System.Collections.ArrayList();
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Certificados_Parametros("1",
                                    "3", ((objUsario)Session["usuarios"]).SCodigoEmp, "2", "1",
                                    ((objUsario)Session["usuarios"]).SCodigoUser, (txtCapital.Text), (txtPlazoDias.Text),
                                    "VC", "2", "1", "N",out arr, out sPV_Error, out sError);

            try
            {
                txtTasa.Text = arr[2].ToString();
                txtTasa.Enabled = false;
            }
            catch { }
            txtObservaciones.Focus();
        }
    }

    protected void txtIdFiltroNombre_TextChanged(object sender, EventArgs e)
    {
        if (txtIdFiltroNombre.Text.Length == 0 || txtIdFiltroNombre.Text.Length > 13 || txtIdFiltroNombre.Text.Length < 10)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar un número de CI/RUC valido..");
            txtIdFiltroNombre.Text = "";
            return;
        }

        if (ddlFiltroBusqueda.SelectedValue.Equals("2"))
        {
            #region
            string sMensajeError, sEtiqueta;
            bool existeSocio = verificarExistenciaSocio(txtId.Text, out sMensajeError, out sEtiqueta);
            rbSocioSI.Checked = existeSocio;
            rbSocioNO.Checked = !existeSocio;
            if (sMensajeError.Length > 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            #endregion


            txtNombres.Enabled = true;
            txtApellidos.Enabled = true;
            txtApellidos.Focus();
        }

    }

    protected void txtRuc_TextChanged(object sender, EventArgs e)
    {
        string sPV_Error, sError;
        if (txtRuc.Text.Trim().Length == 0)
        {
            return;
        }
        try
        {
            txtCapital.Text = "";

            //DataSet dt = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select s.*, "
            //                                                                                   + "(select mcli_calle_prin || ' ' || mcli_numerocasa || ' ' || mcli_calle_secu "
            //                                                                                   + "from socios_direcciones "
            //                                                                                   + "where codigo_socio = s.codigo_socio "
            //                                                                                   + "and fecha_ingreso in (select max(fecha_ingreso) from socios_direcciones "
            //                                                                                   + "where codigo_socio = s.codigo_socio "
            //                                                                                   + "and rownum = 1)) direccion "
            //                                                                                   + "from socios s where trim(mcli_numero_id) = '" + txtRuc.Text
            //                                                                                   + "' and  trim(codigo_identificacion)='R'", out sError));
            DataSet dt = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select vds.mcli_calle_prin|| ' ' ||vds.mcli_numerocasa|| ' ' ||vds.mcli_calle_secu as direccion " +
                                                                                               "from v_datos_socios vds " +
                                                                                               "where trim(mcli_numero_id) = '" + txtRuc.Text + "' " +
                                                                                               "and trim(codigo_identificacion)='R'", out sError));

            if (dt.Tables[0].Rows.Count != 0)
            {
                rbSocioSI.Checked = true;
                rbSocioNO.Checked = false;
            }
            else
            {
                rbSocioSI.Checked = false;
                rbSocioNO.Checked = true;
            }

            try
            {
                string sMensaje, sPVError;
                bool existe = (new clsMantenimiento((objGeneral)Session["servidor"])).VerificarExistenciaPosibleSocio(txtRuc.Text, out sMensaje, out sPVError, out sError);
                if (existe)
                {
                    if (sPVError.Length > 0)
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EXISTENCIA SOCIO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EXISTENCIA SOCIO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    if (sMensaje.Length > 0)
                    {
                        //txtRuc.Text = "";
                        txtNombEmpresa.Enabled = true;
                        txtApellidos.Enabled = true;
                        txtNombres.Enabled = true;

                        OKMessageBox3.ShowMessage(sMensaje+ " Pueder realizar las Gestiones...");
                        //return;
                    }

                }
                else
                {
                    txtNombEmpresa.Enabled = true;
                    txtApellidos.Enabled = true;
                    txtNombres.Enabled = true;
                    //txtDireccion.Text = dt.Tables[0].Rows[0]["direccion"].ToString();
                    //rbSocioSI.Checked = true;
                    //rbSocioNO.Checked = false;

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

                string message = "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName; ;
                string caption = "Exception : CONSULTA POSIBLE SOCIO <br>";
               // OKMessageBox1.ShowMessage(message, caption);

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", caption, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, caption);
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
            txtSocio.Text = "";

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlTipoOperacionGestion_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool mostrarCapas = ddlTipoOperacionGestion.SelectedValue == "CREDITO" || ddlTipoOperacionGestion.SelectedValue == "INVERSION" || ddlTipoOperacionGestion.SelectedValue == "TCREDITO";
        divFechaTentativa.Visible = mostrarCapas;
        divCapital.Visible = mostrarCapas;
        divTasa.Visible = mostrarCapas;
        divPlazo.Visible = mostrarCapas;

        txtFechaNegociacion.Text = null;
        txtCapital.Text = null;
        txtPlazoDias.Text = null;
        txtTasa.Text = null;
        txtObservacionGestion.Text = null;
    }


    protected void grdTransacGestiones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdTransacGestiones.Rows.Count; i++)
                    grdTransacGestiones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                txtPersonaSocio.Text = ((Label)grdTransacGestiones.Rows[rowNum].FindControl("lblNombresGRD")).Text;
                string id = ((Label)grdTransacGestiones.Rows[rowNum].FindControl("lblCodIDGRD")).Text;
                lblGSTNumIdentificacion.Text = id;
                txtFechaGestion.Text = "";
                txtObservacionGestion.Text = "";

                CargarGrdGestiones(id);
                grdTransacGestiones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                //ModalPopupExtender7.Hide();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GESTIONES TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GESTIONES TRANSACCIONES");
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

    protected void cmdBuscaTransGestion_Click(object sender, EventArgs e)
    {

        string sMensajeError, sEtiqueta;
        ListarTransaccGestiones(rbGSTTipoBuscaGestion.SelectedValue, txtIdTransGestion.Text, true, out sMensajeError, out sEtiqueta);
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

        //ModalPopupExtender7.Show();
    }

    protected void rbGSTTipoBuscaGestion_SelectedIndexChanged(object sender, EventArgs e)
    {
        Label2.Text = "BUSQUEDA";
        
        if (rbGSTTipoBuscaGestion.SelectedValue == "USU")
        {
            txtIdTransGestion.Enabled = false;
            ddlUsuario.Enabled = true;
            ddlTipoOpTransGestion.Enabled = false;
            txtFechaFactInicio.Visible = false;
            Image3.Visible = false;
            txtFechaFactFinal.Visible = false;
            Image1.Visible = false;
        }

        if (rbGSTTipoBuscaGestion.SelectedValue == "TO")
        {
            txtIdTransGestion.Enabled = false;
            ddlUsuario.Enabled = false;
            ddlTipoOpTransGestion.Enabled = true;
            txtFechaFactInicio.Visible = false;
            Image3.Visible = false;
            txtFechaFactFinal.Visible = false;
            Image1.Visible = false;
        }

        if (rbGSTTipoBuscaGestion.SelectedValue == "ID")
        {
            txtIdTransGestion.Enabled = true;
            ddlUsuario.Enabled = false;
            ddlTipoOpTransGestion.Enabled = false;
            txtFechaFactInicio.Visible = false;
            Image3.Visible = false;
            txtFechaFactFinal.Visible = false;
            Image1.Visible = false;
        }

        if (rbGSTTipoBuscaGestion.SelectedValue == "FE")
        {
            txtIdTransGestion.Enabled = false;
            ddlUsuario.Enabled = false;
            ddlTipoOpTransGestion.Enabled = false;
            txtFechaFactInicio.Visible = true;
            Image3.Visible = true;
            txtFechaFactFinal.Visible = true;
            Image1.Visible = true;
        }
    }



    protected void grdTransacGestiones_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DataSet dtEmpleados = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_usuario, usu_apellidos || ' ' || usu_nombres nombres from sifv_usuarios_sistema order by usu_apellidos ", out sError));
                if (sError.Length == 0)
                {
                    if (dtEmpleados.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEmpleados");
                        DropDownList1.DataSource = dtEmpleados.Tables[0];
                        DropDownList1.DataTextField = "NOMBRES";
                        DropDownList1.DataValueField = "codigo_usuario";
                        DropDownList1.DataBind();

                        //DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblCodigoEmpleadoReemplazo")).Text;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR EMPLEADOS");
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ESTADOS GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ESTADOS GRID");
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

    protected void cmbGuarda_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            bool b = false;
            DataSet ds = (DataSet)ViewState["GestionTransGestion"];
            string sErrorCreditos = "", sPV_Error = "";

            DataTable dtGestionTransGestion = new DataTable("GestionTransGestion");

            dtGestionTransGestion.Columns.Add("pn_num_gestion");
            dtGestionTransGestion.Columns.Add("pv_num_identificacion");
            dtGestionTransGestion.Columns.Add("pd_fecha_gestion");
            dtGestionTransGestion.Columns.Add("pv_tipo_operacion");
            dtGestionTransGestion.Columns.Add("pn_codigo_usuario");
            dtGestionTransGestion.Columns.Add("pn_codigo_usr_reemplaza");
            dtGestionTransGestion.Columns.Add("pv_estado");
            

            for (int i = 0; i < grdTransacGestiones.Rows.Count; i++)
            {

                bool bSelec = ((CheckBox)grdTransacGestiones.Rows[i].FindControl("chkSelec")).Checked;
                if (bSelec)
                {
                    DataRow drAS = dtGestionTransGestion.NewRow();
                    drAS["pn_num_gestion"] = ((Label)grdTransacGestiones.Rows[i].FindControl("lblNumGesion")).Text;
                    drAS["pv_num_identificacion"] = ((Label)grdTransacGestiones.Rows[i].FindControl("lblCodIDGRD")).Text;
                    drAS["pd_fecha_gestion"] = ((Label)grdTransacGestiones.Rows[i].FindControl("lblFechaIngresoGRD")).Text;
                    drAS["pv_tipo_operacion"] = ((Label)grdTransacGestiones.Rows[i].FindControl("lblTipoOperacionGRD")).Text;
                    string sCodUsr = ((Label)grdTransacGestiones.Rows[i].FindControl("lblCodUsuarioGRD")).Text;

                    if (sCodUsr.Length == 0)
                    {
                        drAS["pn_codigo_usuario"] = 0;
                    }
                    else
                    {
                        drAS["pn_codigo_usuario"] = ((Label)grdTransacGestiones.Rows[i].FindControl("lblCodUsuarioGRD")).Text;
                    }
                    
                    drAS["pn_codigo_usr_reemplaza"] = ((DropDownList)grdTransacGestiones.Rows[i].FindControl("ddlEmpleados")).SelectedValue.ToString();
                    drAS["pv_estado"] = ((Label)grdTransacGestiones.Rows[i].FindControl("lblEstdo")).Text;
                    


                    dtGestionTransGestion.Rows.Add(drAS);


                    b = (new clsMantenimiento((objGeneral)Session["servidor"])).AutorizarTransaccGestion(dtGestionTransGestion, out sPV_Error, out sError);

                    if (!b || sError.Trim().Length != 0)
                    {
                        sErrorCreditos = sErrorCreditos + "Gestión : " + "<br>" +
                                                          "ERROR : " + sError + "<br>";
                    }

                }
            }

            if (b)
            {
                OKMessageBox1.ShowMessage("Registros Actualizados..");
                //ListarsolicitudesPend();
            }
            else
            {
                OKMessageBox1.ShowMessage("Las siguientes solicitudes no se actualizaron debido algun problema." + "<br>" +
                                          sErrorCreditos);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOLICITUDES NO ACTUALIZADAS", sErrorCreditos, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            }
        }
        catch (Exception ex)
        {
           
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

    protected void chkTodasOpciones_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTodasOpciones.Checked == true)
        {
            for (int i = 0; i < grdTransacGestiones.Rows.Count; i++)
            {
                ((CheckBox)grdTransacGestiones.Rows[i].FindControl("chkSelec")).Checked = true;
                grdTransacGestiones.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }

            //ddlOpciones.SelectedValue = "S";
        }
        else
        {
            for (int i = 0; i < grdTransacGestiones.Rows.Count; i++)
            {
                ((CheckBox)grdTransacGestiones.Rows[i].FindControl("chkSelec")).Checked = false;
                grdTransacGestiones.Rows[i].BackColor = System.Drawing.Color.White;
            }

            //ddlOpciones.SelectedValue = "N";
        }
    }


}