using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaSPI;
using System.Diagnostics;
using CapaDeValidacion;

public partial class SPI_DebitarSPI : System.Web.UI.Page
{
    //****Autor : Walter Acevedo
    //****Fecha : 22/08/2016

    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BC3_GEN_TRANS_SPI1";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);

            lblNUMREGSEC.Text = "0";
            lblSecuencia.Text = "0";
            lblaux.Text = "N";

            dsSRP.dtTransaferenciasDebitarDataTable dtTransaDeb = new dsSRP.dtTransaferenciasDebitarDataTable();
            ViewState.Add("transaDebita", dtTransaDeb);
            grdTransaSeleccionadas.DataSource = dtTransaDeb;
            grdTransaSeleccionadas.DataBind();
        }
    }

    void ListSociosSPIDedita(string sFechaIncial, string sFechaFinal, string sTipoBusqueda, string sSeuencia, string sFiltro, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsSPI(objGen)).ListaSociosSPI(sFechaIncial, sFechaFinal, sTipoBusqueda, sSeuencia, sFiltro, out sError);
            if (sError.Length == 0)
            {
                grdCuentasSociosSPI.DataSource = ds.Tables[0];
                grdCuentasSociosSPI.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR LISTA SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTA SOCIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR LISTA SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR LISTA SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListaSecuencias(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSPI((objGeneral)Session["servidor"])).ListaSecuenciasSPI(out sError);
            if (sError.Length == 0)
            {
                grdSecuencias.DataSource = ds.Tables[0];
                grdSecuencias.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR SECUENCIAS";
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

            sEtiqueta = "Exception :  LISTAR SECUENCIAS";
            sMensajeError = "Ha ocurrido un error al momento de listar las secuencias" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void GuardaDebito(out string MensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        MensajeError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            for (int i = 0; i < grdTransaSeleccionadas.Rows.Count; i++)
            {
                if ((new clsSPI(objGen)).GrabarDebitoSP1(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                         ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodSocioGRDTRX")).Text, ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblNumCuentaGRDTRX")).Text,
                                                         ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodProdGRDTRX")).Text, ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodTransaGRDTRX")).Text,
                                                         ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodConcepGRDTRX")).Text, ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblTotEfectivoGRDTRX")).Text,
                                                         ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCostoTransaGRDTRX")).Text, ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblMovNUmComprobGRDTRX")).Text,
                                                         ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblMoviObserGRDTRX")).Text, ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodSucurTGRDTRX")).Text,
                                                         ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodAgenciaGRDTRX")).Text, ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodSucurSGRDTRX")).Text,
                                                         ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodUsuarioGRDTRX")).Text, ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodMaquinaGRDTRX")).Text,
                                                         ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodBancoGRDTRX")).Text, ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodMoviGRDTRX")).Text, out sPVError, out sError))
                {
                    if (sPVError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR DEBITO SPI";
                        MensajeError = "MENSAJE_BD : GUARDAR DEBITO SPI <br>" + sPVError + "<br>" +
                                             "Código Movimiento: " + ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodMoviGRDTRX")).Text + "<br>" +
                                             "Dueño : " + ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblNomDuenioGRDTRX")).Text;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR DEBITO SPI";
                    MensajeError = "ERROR : GUARDAR DEBITO SPI <br>" + sError + "<br>" +
                                              "Código Movimiento: " + ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodMoviGRDTRX")).Text + "<br>" +
                                              "Dueño : " + ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblNomDuenioGRDTRX")).Text;
                    return;
                }

            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GUARDAR DEBITO SPI";
            MensajeError = "" + ex;
            return;
        }
    }

    public void GuardaEliminaOrdenante(out string MensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        MensajeError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            for (int i = 0; i < grdTransaSeleccionadas.Rows.Count; i++)
            {
                if ((new clsSPI(objGen)).GrabarEliminaOrdenante(((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblNumCuentaGRDTRX")).Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                 ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodProdGRDTRX")).Text,
                                                                 ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblTotEfectivoGRDTRX")).Text,
                                                                 ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCostoTransaGRDTRX")).Text,
                                                                 ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodMoviGRDTRX")).Text, out sPVError, out sError))
                {
                    if (sPVError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : ELIMINAR ORDENANTE";
                        MensajeError = "MENSAJE BD : ELIMINAR ORDENANTE <br>" + sPVError + "<br>" +
                                             "Código Movimiento: " + ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodMoviGRDTRX")).Text + "<br>" +
                                             "Dueño : " + ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblNomDuenioGRDTRX")).Text;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : ELIMINAR ORDENANTE";
                    MensajeError = "ERROR : ELIMINAR ORDENANTE <br>" + sError + "<br>" +
                                                                    "Código Movimiento: " + ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblCodMoviGRDTRX")).Text + "<br>" +
                                                                    "Dueño : " + ((Label)grdTransaSeleccionadas.Rows[i].FindControl("lblNomDuenioGRDTRX")).Text;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : ELIMINAR ORDENANTE";
            MensajeError = "" + ex;
            return;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string Error2, sMensajeError, sEtiqueta;

        GuardaDebito(out Error2, out sEtiqueta);
        if (Error2.Length == 0)
        {
            dsSRP.dtTransaferenciasDebitarDataTable dtTransaDeb = new dsSRP.dtTransaferenciasDebitarDataTable();
            ViewState.Add("transaDebita", dtTransaDeb);
            grdTransaSeleccionadas.DataSource = dtTransaDeb;
            grdTransaSeleccionadas.DataBind();

            OKMessageBox1.ShowMessage("Los Debitos se Realizaron Exitosamente...");
            ListSociosSPIDedita(TxtFechaInicial.Text, txtFechaFinal.Text, rblTipoBusqueda.SelectedValue, lblSecuencia.Text, "", out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string Error2, sMensajeError, sEtiqueta;

        GuardaEliminaOrdenante(out Error2, out sEtiqueta);
        if (Error2.Length == 0)
        {
            dsSRP.dtTransaferenciasDebitarDataTable dtTransaDeb = new dsSRP.dtTransaferenciasDebitarDataTable();
            ViewState.Add("transaDebita", dtTransaDeb);
            grdTransaSeleccionadas.DataSource = dtTransaDeb;
            grdTransaSeleccionadas.DataBind();

            OKMessageBox1.ShowMessage("La Eliminacion del Ordenante se Realizo Exitosamente...");
            ListSociosSPIDedita(TxtFechaInicial.Text, txtFechaFinal.Text, rblTipoBusqueda.SelectedValue, lblSecuencia.Text, "", out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnDebitar_Click(object sender, EventArgs e)
    {
        if (grdTransaSeleccionadas.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No existe ninguna transacción para realizar el débito.");
            return;
        }

        SINOMessageBox1.ShowMessage("Esta Seguro de Realizar los Debitos?");
    }
    protected void btnEliminaOrdenante_Click(object sender, EventArgs e)
    {
        if (grdTransaSeleccionadas.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No existe ninguna transacción para eliminar.");
            return;
        }

        SINOMessageBox2.ShowMessage("Esta seguro de Eliminar el Ordenante?");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "", sEtiqueta; ;
        try
        {
            (new clsValidacion()).ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "FECHAS");
                return;
            }

            ListSociosSPIDedita(TxtFechaInicial.Text, txtFechaFinal.Text, rblTipoBusqueda.SelectedValue, lblSecuencia.Text, "", out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        divFechas.Visible = false;
        divSecuencias.Visible = false;
        pnlTipoBusqueda.Enabled = false;
        txtFiltro.Text = null;
        lblaux.Text = "N";

        rblTipoBusquedaSec.SelectedValue = "CTA";

        TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
        txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();

        grdCuentasSociosSPI.DataSource = null;
        grdCuentasSociosSPI.DataBind();

        if (rblTipoBusqueda.SelectedValue == "FEC")
        {
            divFechas.Visible = true;
        }

        if (rblTipoBusqueda.SelectedValue == "SEC")
        {
            divSecuencias.Visible = true;
            pnlTipoBusqueda.Enabled = true;

            ListaSecuencias(out sMensajeError, out sEtiqueta);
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
    }

    protected void grdSecuencias_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                grdSecuencias.Rows[int.Parse(lblNUMREGSEC.Text)].BackColor = System.Drawing.Color.White;

                int NumREG = int.Parse(e.CommandArgument.ToString());

                lblNUMREGSEC.Text = NumREG.ToString();

                grdSecuencias.Rows[NumREG].BackColor = System.Drawing.Color.Yellow;

                lblSecuencia.Text = ((Label)grdSecuencias.Rows[NumREG].FindControl("lblSecuenciaGRDSEC")).Text;

                ListSociosSPIDedita(TxtFechaInicial.Text, txtFechaFinal.Text, rblTipoBusqueda.SelectedValue, lblSecuencia.Text, "", out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }

                lblaux.Text = "S";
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SECUENCIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SECUENCIAS");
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

    protected void btnBuscarFiltro_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sMensaje = "";

        if (lblaux.Text != "S")
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar una secuencia.");
            return;
        }

        if (txtFiltro.Text.Length == 0)
        {
            if (rblTipoBusquedaSec.SelectedValue == "CTA")
                sMensaje = "Tiene que ingresar el número de cuenta.";

            if (rblTipoBusquedaSec.SelectedValue == "BEN")
                sMensaje = "Tiene que ingresar el nombre del beneficiario.";

            if (rblTipoBusquedaSec.SelectedValue == "BAN")
                sMensaje = "Tiene que ingresar el nombre del banco.";

            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje);
                return;
            }
        }

        try
        {
            if (rblTipoBusquedaSec.SelectedValue == "CTA")
            {
                int sCta = int.Parse(txtFiltro.Text);
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Cuenta no valida, ingrese otro número de cuenta.");
            return;
        }

        ListSociosSPIDedita(TxtFechaInicial.Text, txtFechaFinal.Text, rblTipoBusquedaSec.SelectedValue, lblSecuencia.Text, txtFiltro.Text, out sMensajeError, out sEtiqueta);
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

    protected void rblTipoBusquedaSec_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFiltro.Text = null;
    }

    protected void grdCuentasSociosSPI_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            try
            {
                for (int i = 0; i < grdCuentasSociosSPI.Rows.Count; i++)
                    grdCuentasSociosSPI.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());



                DataTable dtTransaDeb = (DataTable)ViewState["transaDebita"];

                if (dtTransaDeb.Rows.Count != 0)
                {
                    DataRow[] resulta = dtTransaDeb.Select("CODIGO_MOVIMIENTO='" + ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodMoviGRD")).Text + "'");

                    if (resulta.Count() != 0)
                    {
                        OKMessageBox1.ShowMessage("Ya se agrego la transacción: " + ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodMoviGRD")).Text + "");
                        return;
                    }
                }

                grdCuentasSociosSPI.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                dtTransaDeb.Rows.Add(((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodMonedaGRD")).Text,//--CODIGO_MONEDA
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodSocioGRD")).Text,//--CODIGO_SOCIO
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblNumCuentaGRD")).Text,//--CUEN_NUMERO_CUENTA
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodProdGRD")).Text,//--CODIGO_PRODUCTO
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodTransaGRD")).Text,//--CODIGO_TRANSACCION
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodConcepGRD")).Text,//--CODIGO_CONCEPTO
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblTotEfectivoGRD")).Text,//--MOVI_TOTAL_EFEC
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCostoTransaGRD")).Text,//--COSTO_TRAN
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblMovNUmComprobGRD")).Text,//--MOVI_NUMERO_COMPROB
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblMoviObserGRD")).Text,//--MOVI_OBSERVAC
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodSucurTGRD")).Text,//--SUCURSALT
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodAgenciaGRD")).Text,//--CODIGO_AGENCIA
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodSucurSGRD")).Text,//--SUCURSALS
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodUsuarioGRD")).Text,//--CODIGO_USUARIO
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodMaquinaGRD")).Text,//--CODIGO_MAQUINA
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodBancoGRD")).Text,//--CODIGO_BANCO
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblCodMoviGRD")).Text,//--CODIGO_MOVIMIENTO

                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblNumCuentaDepGRD")).Text,//--CUENTA_DEP
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblNomDuenioGRD")).Text,//--DUENIO_DEP
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblNomBancoGRD")).Text,//--NOMBRE_BANCO
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblTipCueDepGRD")).Text,//--TIPCUE_DEP
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblFechaValorGRD")).Text,//--FECHA_VALOR
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblFecTransaGRD")).Text,//--MOVI_FECHA_TRANSA
                                     ((Label)grdCuentasSociosSPI.Rows[sNUMROW].FindControl("lblTotChequeGRD")).Text//--MOVI_TOTAL_CHEQ
                                   );

                ViewState["transaDebita"] = dtTransaDeb;
                grdTransaSeleccionadas.DataSource = dtTransaDeb;
                grdTransaSeleccionadas.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  AGREGAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  AGREGAR TRANSACCIONES");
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

    protected void grdTransaSeleccionadas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtTransaDeb = (DataTable)ViewState["transaDebita"];

                dtTransaDeb.Rows.RemoveAt(rowNum);
                ViewState["transaDebita"] = dtTransaDeb;

                grdTransaSeleccionadas.DataSource = dtTransaDeb;
                grdTransaSeleccionadas.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ELMINAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ELMINAR TRANSACCIONES");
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

    protected void lnkbtnAgregarTodo_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtTransaDeb = (DataTable)ViewState["transaDebita"];

            for (int i = 0; i < grdCuentasSociosSPI.Rows.Count; i++)
            {
                grdCuentasSociosSPI.Rows[i].BackColor = System.Drawing.Color.Yellow;

                dtTransaDeb.Rows.Add(((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodMonedaGRD")).Text,//--CODIGO_MONEDA
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodSocioGRD")).Text,//--CODIGO_SOCIO
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblNumCuentaGRD")).Text,//--CUEN_NUMERO_CUENTA
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodProdGRD")).Text,//--CODIGO_PRODUCTO
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodTransaGRD")).Text,//--CODIGO_TRANSACCION
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodConcepGRD")).Text,//--CODIGO_CONCEPTO
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblTotEfectivoGRD")).Text,//--MOVI_TOTAL_EFEC
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCostoTransaGRD")).Text,//--COSTO_TRAN
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblMovNUmComprobGRD")).Text,//--MOVI_NUMERO_COMPROB
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblMoviObserGRD")).Text,//--MOVI_OBSERVAC
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodSucurTGRD")).Text,//--SUCURSALT
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodAgenciaGRD")).Text,//--CODIGO_AGENCIA
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodSucurSGRD")).Text,//--SUCURSALS
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodUsuarioGRD")).Text,//--CODIGO_USUARIO
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodMaquinaGRD")).Text,//--CODIGO_MAQUINA
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodBancoGRD")).Text,//--CODIGO_BANCO
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblCodMoviGRD")).Text,//--CODIGO_MOVIMIENTO

                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblNumCuentaDepGRD")).Text,//--CUENTA_DEP
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblNomDuenioGRD")).Text,//--DUENIO_DEP
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblNomBancoGRD")).Text,//--NOMBRE_BANCO
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblTipCueDepGRD")).Text,//--TIPCUE_DEP
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblFechaValorGRD")).Text,//--FECHA_VALOR
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblFecTransaGRD")).Text,//--MOVI_FECHA_TRANSA
                                     ((Label)grdCuentasSociosSPI.Rows[i].FindControl("lblTotChequeGRD")).Text//--MOVI_TOTAL_CHEQ
                                   );
            }

            ViewState["transaDebita"] = dtTransaDeb;
            grdTransaSeleccionadas.DataSource = dtTransaDeb;
            grdTransaSeleccionadas.DataBind();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  AGREGAR TODO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  AGREGAR TODO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkbtnEliminarTodos_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtTransaDeb = (DataTable)ViewState["transaDebita"];

            ViewState["transaDebita"] = null;

            dsSRP.dtTransaferenciasDebitarDataTable dtTransaDeb1 = new dsSRP.dtTransaferenciasDebitarDataTable();
            ViewState.Add("transaDebita", dtTransaDeb1);
            grdTransaSeleccionadas.DataSource = dtTransaDeb1;
            grdTransaSeleccionadas.DataBind();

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ELMINAR TODO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ELMINAR TODO");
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
