using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using System.Collections;
using ClosedXML.Excel;
using System.Diagnostics;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using CapaDeValidacion;
using Newtonsoft.Json;

public partial class _Default : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sMensaje;
    ArrayList arrForm;
    private DataSet dtExcel, dtPDF;
    DataTable Tabla = new DataTable();
    const string CODIGO_OPCION = "GeneradorConsultasCompleto";

    // Variable global para almacenar los parámetros dinámicos del JSON REQUEST para el API 
    static Dictionary<string, object> parametros = new Dictionary<string, object>();
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    void CargarDatosGrupos()
    {
        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportes("", "", out sError);
            if (sError.Length == 0)
            {
                grdGrupos.DataSource = dt.Tables[0];
                grdGrupos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS REPORTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS REPORTES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void CargarVariables()
    {
        try
        {
            DataSet dt = (new clsParametrosVariables((objGeneral)Session["servidor"])).CargarDatosParametrosVariables("1", "", out sError);
            if (sError.Length == 0)
            {
                grdVariables.DataSource = dt.Tables[0];
                grdVariables.DataBind();
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS VARIABLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS VARIABLES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS VARIABLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS VARIABLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void CargarReportes()
    {
        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportes(lblCodigo.Text, "", out sError);
            if (sError.Length == 0)
            {
                grdReportes.DataSource = dt.Tables[1];
                grdReportes.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS REPORTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS REPORTES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (((objUsario)Session["usuarios"]) == null)
        {
            Response.Redirect("~/Default.aspx");
        }

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarDatosGrupos();
            CargarVariables();

            TabContainer1.Tabs[1].Visible = false;
            CargarReportesXMl();

            pnlBotonesExportar.Enabled = false;

            // Inicialización al cargar la página por primera vez
            parametros.Clear();
        }
    }

    void CargarReportesXMl()
    {
        try
        {
            string sSen = "SELECT * FROM SIFV_OPCIONES_GENERADOR ORDER BY CODIGO_OPCION";
            DataSet dtSen = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL(sSen, out sError);
            if (sError.Length == 0)
            {
                ddlReportes.DataTextField = "DESCRIPCION";
                ddlReportes.DataValueField = "CODIGO_OPCION";

                ddlReportes.DataSource = dtSen.Tables[0];
                ddlReportes.DataBind();
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR REPORTES XML", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR REPORTES XML");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR REPORTES XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR REPORTES XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtCodGrupo.Text = null;
        txtNomGrupo.Text = null;
    }
    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        if (txtCodGrupo.Text.Length != 0 && txtNomGrupo.Text.Length != 0)
        {
            GrabarGrupos();
            CargarDatosGrupos();
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no estan Completos...", "ATENCÓN");
        }
    }

    void GrabarGrupos()
    {
        try
        {
            if ((new clsReportes((objGeneral)Session["servidor"])).GrabarDatosGruposReportes(txtCodGrupo.Text, txtNomGrupo.Text,
                                                                            "GRABAR", out sMensaje, out sError))
            {
                OKMessageBox1.ShowMessage(sMensaje);

            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR GRUPOS REPORTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GRABAR GRUPOS REPORTES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR GRUPOS REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GRABAR GRUPOS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void EliminarGrupos()
    {

        try
        {
            if ((new clsReportes((objGeneral)Session["servidor"])).GrabarDatosGruposReportes(txtCodGrupo.Text, txtNomGrupo.Text,
                                                                            "ELIMINAR", out sMensaje, out sError))
            {
                OKMessageBox1.ShowMessage(sMensaje);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR GRUPOS REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GRABAR GRUPOS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdGrupos_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodigo.Text = grdGrupos.SelectedRow.Cells[0].Text;
        txtCodGrupo.Text = grdGrupos.SelectedRow.Cells[0].Text;
        txtNomGrupo.Text = grdGrupos.SelectedRow.Cells[1].Text;

        txtNomConsulta.Text = null;
        txtTituloConsulta.Text = null;
        txtConsulta.Text = null;

        TabContainer1.Tabs[1].Visible = false;

        CargarReportes();

        txtOrden.Text = (grdReportes.Rows.Count + 1).ToString();

        pnlBotonesExportar.Enabled = false;
    }
    protected void grdReportes_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodGrupo.Text = ((TextBox)grdReportes.SelectedRow.Cells[1].FindControl("txtCodigoGrupo")).Text;
        lblCodOrden.Text = grdReportes.SelectedRow.Cells[1].Text;
        lblEjecutaApi.Text = grdReportes.SelectedRow.Cells[5].Text;
        TabContainer1.Tabs[1].Visible = false;

        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportes(lblCodGrupo.Text, lblCodOrden.Text, out sError);

            txtOrden.Text = dt.Tables[0].Rows[0]["orden"].ToString();
            txtNomConsulta.Text = dt.Tables[0].Rows[0]["nombre_reporte"].ToString();
            txtTituloConsulta.Text = dt.Tables[0].Rows[0]["titulo_reporte"].ToString();
            txtConsulta.Text = dt.Tables[0].Rows[0]["consulta_sql"].ToString();
            TabContainer1.ActiveTabIndex = 0;

            pnlBotonesExportar.Enabled = false;
        }
        catch { }
    }

    protected void btnGrabar1_Click(object sender, EventArgs e)
    {
        if (txtNomGrupo.Text.Length != 0 && txtOrden.Text.Length != 0 && txtNomConsulta.Text.Length != 0 && txtConsulta.Text.Length != 0)
        {
            GrabarReportes();
            CargarReportes();
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no estan Completos...", "ATENCIÓN");
        }
    }


    void GrabarReportes()
    {
        try
        {
            if ((new clsReportes((objGeneral)Session["servidor"])).GrabarDatosConsultasReportes(txtCodGrupo.Text, txtOrden.Text,
                                            txtNomConsulta.Text, txtConsulta.Text, txtTituloConsulta.Text, "GRABAR", out sMensaje, out sError))
            {
                OKMessageBox1.ShowMessage(sMensaje);
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensaje);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR CONSULTAS REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GRABAR CONSULTAS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void EliminarReportes()
    {
        try
        {
            if ((new clsReportes((objGeneral)Session["servidor"])).GrabarDatosConsultasReportes(txtCodGrupo.Text, txtOrden.Text,
                                            txtNomConsulta.Text, txtConsulta.Text, txtTituloConsulta.Text, "ELIMINAR", out sMensaje, out sError))
            {
                OKMessageBox1.ShowMessage(sMensaje);
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensaje);
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR CONSULTAS REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GRABAR CONSULTAS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void posicionar()
    {
        pnlAgregarControles.Visible = true;

        int iPosI = -1, iPosF = -1;
        ArrayList arrList = new ArrayList();
        arrForm = new ArrayList();
        while (true)
        {
            iPosI = txtConsulta.Text.IndexOf("&", iPosF + 1);
            if (iPosI == -1)
                break;
            else
            {
                iPosF = txtConsulta.Text.IndexOf("&", iPosI + 1);
                if (iPosF == -1)
                    break;
                else
                {
                    string sCad = txtConsulta.Text.Substring(iPosI + 1, iPosF - iPosI - 1);
                    Boolean ban = true;
                    for (int i = 0; i < arrForm.Count; i++)
                        if (arrForm[i].ToString().Equals(sCad))
                        {
                            ban = false;
                            break;
                        }
                    if (ban)
                    {
                        arrForm.Add(sCad);
                    }
                }
            }
        }
        int iTextos = 0, iNumeros = 0, iFechas = 0, iFecha_hora = 0, iCombos = 0, iEstaticas = 0;
        for (int i = 0; i < grdVariables.Rows.Count; i++)
            for (int j = 0; j < arrForm.Count; j++)
                if (((TextBox)grdVariables.Rows[i].FindControl("txtVariable")).Text.Equals("&" + arrForm[j] + "&"))
                {
                    arrList.Add((new clsObjetoItems(((TextBox)grdVariables.Rows[i].FindControl("txtVarEtiqueta")).Text, arrForm[j].ToString(),
                                                    ((TextBox)grdVariables.Rows[i].FindControl("txtVarTipoVar")).Text,
                                                    ((TextBox)grdVariables.Rows[i].FindControl("txtVarConsulta")).Text, arrForm[j].ToString())));

                    if (((TextBox)grdVariables.Rows[i].FindControl("txtVarTipoVar")).Text.Equals("Textos"))
                        iTextos++;
                    if (((TextBox)grdVariables.Rows[i].FindControl("txtVarTipoVar")).Text.Equals("Numeros"))
                        iNumeros++;
                    if (((TextBox)grdVariables.Rows[i].FindControl("txtVarTipoVar")).Text.Equals("Fechas"))
                        iFechas++;
                    if (((TextBox)grdVariables.Rows[i].FindControl("txtVarTipoVar")).Text.Equals("Fecha_Hora"))
                        iFecha_hora++;
                    if (((TextBox)grdVariables.Rows[i].FindControl("txtVarTipoVar")).Text.Equals("Combos"))
                        iCombos++;
                    if (((TextBox)grdVariables.Rows[i].FindControl("txtVarTipoVar")).Text.Equals("Estaticas"))
                        iEstaticas++;
                }


        Session.Add("arreglo", arrList);

        Label[] lblEtiqueta;
        TextBox[] txtTextos;
        TextBox[] txtNumeros;
        TextBox[] txtFechas;
        TextBox[] txtFecha_hora;
        DropDownList[] txtCombos;
        Label[] txtLabels;
        txtTextos = new TextBox[iTextos];
        txtNumeros = new TextBox[iNumeros];
        txtFechas = new TextBox[iFechas];
        txtFecha_hora = new TextBox[iFecha_hora];
        txtCombos = new DropDownList[iCombos];
        txtLabels = new Label[iEstaticas];
        lblEtiqueta = new Label[arrList.Count];
        int iX = 0, iY = 1, iP = 2;
        pnlAgregarControles.Controls.Clear();
        iTextos = 0; iNumeros = 0; iFechas = 0; iFecha_hora = 0; iCombos = 0; iEstaticas = 0;
        for (int i = 0; i < arrList.Count; i++)
        {
            iY += iP;
            clsObjetoItems clO = (clsObjetoItems)arrList[i];
            pnlAgregarControles.Controls.Add(new LiteralControl("<br/>"));
            lblEtiqueta[i] = new Label();
            lblEtiqueta[i].ID = clO.SVariable;
            lblEtiqueta[i].TabIndex = 0;
            lblEtiqueta[i].Text = clO.SNombre;

            if (clO.SVariable == "Cod_Usuario_Sesion" || clO.SVariable == "Cod_Sucursal_Sesion")
                lblEtiqueta[i].Visible = false;

            this.pnlAgregarControles.Controls.Add(lblEtiqueta[i]);
            pnlAgregarControles.Controls.Add(new LiteralControl("<br/>"));

            if (clO.STipo.Equals("Textos"))
            {
                txtTextos[iTextos] = new TextBox();
                txtTextos[iTextos].ID = "Textos_" + clO.SVariable;
                txtTextos[iTextos].ToolTip = "&" + clO.SVariable + "&|" + clO.IPos;
                this.pnlAgregarControles.Controls.Add(txtTextos[iTextos]);
                iTextos++;
            }
            if (clO.STipo.Equals("Numeros"))
            {
                txtNumeros[iNumeros] = new TextBox();
                txtNumeros[iNumeros].ID = "Numeros_" + clO.SVariable;
                txtNumeros[iNumeros].ToolTip = "&" + clO.SVariable + "&|" + clO.IPos;

                if (clO.SVariable == "Cod_Usuario_Sesion" || clO.SVariable == "Cod_Sucursal_Sesion")
                    txtNumeros[iNumeros].Enabled = false;

                this.pnlAgregarControles.Controls.Add(txtNumeros[iNumeros]);
                iNumeros++;
            }
            if (clO.STipo.Equals("Fechas"))
            {
                txtFechas[iFechas] = new TextBox();
                txtFechas[iFechas].ID = "Fechas_" + clO.SVariable;
                txtFechas[iFechas].ToolTip = "&" + clO.SVariable + "&|" + clO.IPos;
                this.pnlAgregarControles.Controls.Add(txtFechas[iFechas]);
                txtFechas[iFechas].Text = DateTime.Now.ToShortDateString();
                iFechas++;
            }
            if (clO.STipo.Equals("Fecha_Hora"))
            {
                txtFecha_hora[iFecha_hora] = new TextBox();
                txtFecha_hora[iFecha_hora].ID = "Fecha_Hora_" + clO.SVariable;
                txtFecha_hora[iFecha_hora].ToolTip = "&" + clO.SVariable + "&|" + clO.IPos;
                this.pnlAgregarControles.Controls.Add(txtFecha_hora[iFecha_hora]);
                txtFecha_hora[iFecha_hora].Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm");
                iFechas++;
            }
            if (clO.STipo.Equals("Combos"))
            {
                txtCombos[iCombos] = new DropDownList();
                txtCombos[iCombos].ID = "Combos_" + clO.SVariable;
                txtCombos[iCombos].ToolTip = "&" + clO.SVariable + "&|" + clO.IPos;

                DataSet dt = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL((new clsComun()).RemplazarValores(clO.SConsulta), out sError);

                txtCombos[iCombos].DataValueField = dt.Tables[0].Columns[0].ColumnName;
                txtCombos[iCombos].DataTextField = dt.Tables[0].Columns[1].ColumnName;
                txtCombos[iCombos].DataSource = dt.Tables[0];
                txtCombos[iCombos].DataBind();
                this.pnlAgregarControles.Controls.Add(txtCombos[iCombos]);
                iCombos++;
            }
            if (clO.STipo.Equals("Estaticas"))
            {
                txtLabels[iEstaticas] = new Label();
                txtLabels[iEstaticas].ID = "Estaticas_" + clO.SVariable;
                txtLabels[iEstaticas].Text = clO.SVariable;
                this.pnlAgregarControles.Controls.Add(txtLabels[iEstaticas]);
                iEstaticas++;
            }

        }

    }

    void Posicionar1()
    {
        int iPosI = -1, iPosF = -1;
        ArrayList arrList = new ArrayList();
        arrForm = new ArrayList();
        while (true)
        {
            iPosI = txtConsulta.Text.IndexOf("&", iPosF + 1);
            if (iPosI == -1)
                break;
            else
            {
                iPosF = txtConsulta.Text.IndexOf("&", iPosI + 1);
                if (iPosF == -1)
                    break;
                else
                {
                    string sCad = txtConsulta.Text.Substring(iPosI + 1, iPosF - iPosI - 1);
                    Boolean ban = true;
                    for (int i = 0; i < arrForm.Count; i++)
                        if (arrForm[i].ToString().Equals(sCad))
                        {
                            ban = false;
                            break;
                        }
                    if (ban)
                    {
                        arrForm.Add(sCad);
                    }
                }
            }
        }
    }

    protected void btnProbar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtConsulta.Text.Length != 0)
            {
                txtConEjecuRepor.Text = txtConsulta.Text;
                txtConEjecuRepor.Text = (new clsComun()).RemplazarValores(txtConEjecuRepor.Text);
                txtConsulta1.Text = txtConEjecuRepor.Text;

                TabContainer1.Tabs[1].Visible = true;

                TabContainer1.ActiveTabIndex = 1;
                posicionar();

                pnlBotonesExportar.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage("No Existe una Consulta...", "ATENCIÓN");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void btnExportarExcel_Click(object sender, EventArgs e)
    {
        if (txtConEjecuRepor.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No Existe una Consulta...");
            return;
        }

        try
        {
            string sSen = "select * from CONF_RESTRICCIONES_REPORTES";
            DataSet dtSen = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL(sSen, out sError);
            ArrayList arrayList = new ArrayList();
            foreach (DataRow dr in dtSen.Tables[0].Rows)
                arrayList.Add(dr["nombre"]);
            Posicionar1();
            //remplazarCaracteres();
            if (!(new clsComun().RestriccionesSentencias(txtConsulta.Text.ToUpper(), arrayList)))
            {
                OKMessageBox1.ShowMessage("No Se Puede Procesar restricciones", "ATENCIÓN");
                return;
            }

            if (pnlAgregarControles.Visible)
                RemplazoValoresConsulta();

            #region //Nueva Funcionalidad para ejecutar API, Agregado por Adrián Carchipulla (06/03/2025)
            try
            {
                if (1 == int.Parse(lblEjecutaApi.Text))
                {
                    dtExcel = new DataSet();
                    this.GetReportApi();
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Error al ejecutar API: " + ex.Message, "Informacion");
                return;
            }
            #endregion

            //++++++++++++++++++++++++++++++++
            string sQl = txtConEjecuRepor.Text;
            int iPosI = 0, iPosF = 0;
            string sCadena = "";

            while (iPosF <= sQl.Length - 2)
            {
                iPosF = sQl.IndexOf("PARTE", iPosI);
                if (iPosF == -1)
                    iPosF = sQl.Length;
                sCadena = sQl.Substring(iPosI, iPosF - iPosI);

                dtExcel = (new clsGeneral((objGeneral)Session["servidor"])).CONSULTAS(((objUsario)Session["usuarios"]).SCodigoUser, lblCodigo.Text, lblCodOrden.Text, sCadena, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA EXPORTAR EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CONSULTA EXPORTAR EXCEL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (dtExcel.Tables != null && dtExcel.Tables.Count > 0)
                {
                    if (dtExcel.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...");
                        return;
                    }
                }
                try
                {
                    iPosF = sQl.IndexOf('\n', iPosF + 1);
                    if (iPosF == -1)
                        break;
                    iPosI = iPosF + 1;
                }
                catch { }
            }


            string ruta = @"C:\REPORTE";

            string sFile = "";

            /*++++++++++++++++++++++++++++++++++++++++*/
            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("DATOS");

            int aux1 = 1;
            if (txtTituloConsulta.Text.Length != 0)
            {
                worksheet.Cell("A" + aux1).SetValue("TITULO : " + txtTituloConsulta.Text).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            string etiqueta = "", valor = "";
            string[] controles = HttpContext.Current.Request.Form.AllKeys;
            ArrayList arrList = (ArrayList)Session["arreglo"];
            for (int i = 0; i < arrList.Count; i++)
            {
                clsObjetoItems obj = (clsObjetoItems)arrList[i];
                if (obj.STipo.Equals("Textos"))
                {
                    for (int j = 0; j < controles.Length; j++)
                    {
                        if (!controles[j].ToUpper().StartsWith("__"))
                        {
                            if (controles[j].EndsWith(obj.SVariable))
                            {
                                valor = obj.SNombre + "  " + (HttpContext.Current.Request.Form[j]);
                                worksheet.Cell("A" + aux1).SetValue(valor).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                                aux1++;
                            }
                        }
                    }
                }
                if (obj.STipo.Equals("Numeros"))
                {
                    for (int j = 0; j < controles.Length; j++)
                    {
                        if (!controles[j].ToUpper().StartsWith("__"))
                        {
                            if (controles[j].EndsWith(obj.SVariable))
                            {
                                valor = obj.SNombre + "  " + (HttpContext.Current.Request.Form[j]);

                                if (obj.SVariable == "Cod_Usuario_Sesion")
                                    valor = obj.SNombre + "  " + ((objUsario)Session["usuarios"]).SCodigoUser;


                                if (obj.SVariable == "Cod_Sucursal_Sesion")
                                    valor = obj.SNombre + "  " + ((objUsario)Session["usuarios"]).SCodSuc;

                                worksheet.Cell("A" + aux1).SetValue(etiqueta + " " + valor).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                                aux1++;
                            }
                        }
                    }
                }
                if (obj.STipo.Equals("Fechas"))
                {
                    for (int j = 0; j < controles.Length; j++)
                    {
                        if (!controles[j].ToUpper().StartsWith("__"))
                        {
                            if (controles[j].EndsWith(obj.SVariable))
                            {
                                valor = obj.SNombre + "  " + (HttpContext.Current.Request.Form[j]);
                                worksheet.Cell("A" + aux1).SetValue(etiqueta + " " + valor).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                                aux1++;
                            }
                        }
                    }
                }
                if (obj.STipo.Equals("Fecha_Hora"))
                {
                    for (int j = 0; j < controles.Length; j++)
                    {
                        if (!controles[j].ToUpper().StartsWith("__"))
                        {
                            if (controles[j].EndsWith(obj.SVariable))
                            {
                                valor = obj.SNombre + "  " + (HttpContext.Current.Request.Form[j]);
                                worksheet.Cell("A" + aux1).SetValue(etiqueta + " " + valor).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                                aux1++;
                            }
                        }
                    }
                }
                if (obj.STipo.Equals("Combos"))
                {
                    for (int j = 0; j < controles.Length; j++)
                    {
                        if (!controles[j].ToUpper().StartsWith("__"))
                        {
                            if (controles[j].EndsWith(obj.SVariable))
                            {
                                valor = obj.SNombre + "  " + (HttpContext.Current.Request.Form[j]);
                                worksheet.Cell("A" + aux1).SetValue(etiqueta + " " + valor).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                                aux1++;
                            }
                        }
                    }
                }
                if (obj.STipo.Equals("Estaticas"))
                {
                    for (int j = 0; j < controles.Length; j++)
                    {
                        if (!controles[j].ToUpper().StartsWith("__"))
                        {
                            if (controles[j].EndsWith(obj.SVariable))
                            {
                                valor = obj.SNombre + "  " + (HttpContext.Current.Request.Form[j]);
                                worksheet.Cell("A" + aux1).SetValue(etiqueta + " " + valor).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                                aux1++;
                            }
                        }
                    }
                }
            }

            worksheet.Cell("A" + aux1).InsertTable(dtExcel.Tables[0].AsEnumerable());
            worksheet.Columns().AdjustToContents();
            workbook.Properties.Keywords = "confidencialcrea, privado, DLP";
            workbook.SaveAs(@"" + ruta + "\\Reporte.xlsx");
            sFile = @"" + ruta + "\\Reporte.xlsx";
            lblRuta.Text = ruta;
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Reporte.xlsx", false);
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA EXPORTAR EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CONSULTA EXPORTAR EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnExportarArchivo_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtConEjecuRepor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No Existe una Consulta...");
                return;
            }

            if (txtSeparador.Text.Trim().Length > 0)
            {
                string sSen = "select * from CONF_RESTRICCIONES_REPORTES";
                DataSet dtSen = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL(sSen, out sError);
                ArrayList arrayList = new ArrayList();
                foreach (DataRow dr in dtSen.Tables[0].Rows)
                    arrayList.Add(dr["nombre"]);
                Posicionar1();
                //remplazarCaracteres();
                if (!(new clsComun().RestriccionesSentencias(txtConsulta.Text.ToUpper(), arrayList)))
                {
                    OKMessageBox1.ShowMessage("No Se Puede Procesar restricciones", "ATENCIÓN");
                    return;
                }

                if (pnlAgregarControles.Visible)
                    RemplazoValoresConsulta();


                string sQl = txtConEjecuRepor.Text;
                int iPosI = 0, iPosF = 0;
                string sCadena = "";

                while (iPosF <= sQl.Length - 2)
                {
                    iPosF = sQl.IndexOf("PARTE", iPosI);
                    if (iPosF == -1)
                        iPosF = sQl.Length;
                    sCadena = sQl.Substring(iPosI, iPosF - iPosI);

                    dtExcel = (new clsGeneral((objGeneral)Session["servidor"])).CONSULTAS(((objUsario)Session["usuarios"]).SCodigoUser, lblCodigo.Text, lblCodOrden.Text, sCadena, out sError);
                    if (sError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA EXPORTAR EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA EXPORTAR ARCHIVO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    if (dtExcel.Tables != null && dtExcel.Tables.Count > 0)
                    {
                        if (dtExcel.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo de Texto...");
                            return;
                        }
                    }

                    try
                    {
                        iPosF = sQl.IndexOf('\n', iPosF + 1);
                        if (iPosF == -1)
                            break;
                        iPosI = iPosF + 1;
                    }
                    catch { }
                }
                string ruta = @"C:\REPORTE";
                Directory.CreateDirectory(ruta);

                StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\Reporte.txt");
                foreach (DataRow dr in dtExcel.Tables[0].Rows)
                {
                    string sLinea = "", linea = "";
                    foreach (DataColumn dc in dtExcel.Tables[0].Columns)
                    {
                        sLinea += dr[dc].ToString() + txtSeparador.Text;
                    }
                    linea = sLinea.Substring(0, sLinea.Length - txtSeparador.Text.Length);
                    objWrite.WriteLine(linea);
                }
                objWrite.Close();

                Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Reporte.txt");
            }
            else
                OKMessageBox1.ShowMessage("Debe Tener Un Separador por lo Menos", "ATENCIÓN");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA EXPORTAR ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA EXPORTAR ARCHIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnArchivoXML_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtConEjecuRepor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No Existe una Consulta...");
                return;
            }

            string sSen = "select * from CONF_RESTRICCIONES_REPORTES";
            DataSet dtSen = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL(sSen, out sError);
            ArrayList arrayList = new ArrayList();
            foreach (DataRow dr in dtSen.Tables[0].Rows)
                arrayList.Add(dr["nombre"]);
            Posicionar1();
            //remplazarCaracteres();
            if (!(new clsComun().RestriccionesSentencias(txtConsulta.Text.ToUpper(), arrayList)))
            {
                OKMessageBox1.ShowMessage("No Se Puede Procesar restricciones", "ATENCIÓN");
                return;
            }

            if (pnlAgregarControles.Visible)
                RemplazoValoresConsulta();


            string sQl = txtConEjecuRepor.Text;
            int iPosI = 0, iPosF = 0;
            string sCadena = "";

            while (iPosF <= sQl.Length - 2)
            {
                iPosF = sQl.IndexOf("PARTE", iPosI);
                if (iPosF == -1)
                    iPosF = sQl.Length;
                sCadena = sQl.Substring(iPosI, iPosF - iPosI);

                dtExcel = (new clsGeneral((objGeneral)Session["servidor"])).CONSULTAS(((objUsario)Session["usuarios"]).SCodigoUser, lblCodigo.Text, lblCodOrden.Text, sCadena, out sError);
                if (sError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA EXPORTAR XML", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA ARCHIVO XML");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                if (dtExcel.Tables != null && dtExcel.Tables.Count > 0)
                {
                    if (dtExcel.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...");
                        return;
                    }
                }

                try
                {
                    iPosF = sQl.IndexOf('\n', iPosF + 1);
                    if (iPosF == -1)
                        break;
                    iPosI = iPosF + 1;
                }
                catch { }
            }
            string ruta = @"C:\REPORTE";
            Directory.CreateDirectory(ruta);

            dtExcel.Tables[0].WriteXml(@"" + ruta + "\\Reporte.XML");

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Reporte.xml");
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA ARCHIVO XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA ARCHIVO XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void RemplazoValoresConsulta()
    {
        // Limpiar los parametros antes de agregar los nuevos
        parametros.Clear();

        string[] controles = HttpContext.Current.Request.Form.AllKeys;
        ArrayList arrList = (ArrayList)Session["arreglo"];
        if (arrList == null) return; // Validación para evitar errores


        for (int i = 0; i < arrList.Count; i++)
        {
            clsObjetoItems obj = (clsObjetoItems)arrList[i];
            if (obj.STipo.Equals("Textos"))
            {
                for (int j = 0; j < controles.Length; j++)
                {
                    if (!controles[j].ToUpper().StartsWith("__"))
                    {
                        if (controles[j].EndsWith(obj.SVariable))
                        {
                            txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace(obj.SVariable, "'" + HttpContext.Current.Request.Form[j] + "'");
                            AgregarParametro(obj.SVariable, HttpContext.Current.Request.Form[j]);//Para Request API Reporteador
                        }
                    }
                }
            }
            if (obj.STipo.Equals("Numeros"))
            {
                for (int j = 0; j < controles.Length; j++)
                {
                    if (!controles[j].ToUpper().StartsWith("__"))
                    {
                        if (controles[j].EndsWith(obj.SVariable))
                        {
                            if (obj.SVariable == "Cod_Usuario_Sesion")
                            {
                                txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace(obj.SVariable, ((objUsario)Session["usuarios"]).SCodigoUser);
                                AgregarParametro(obj.SVariable, ((objUsario)Session["usuarios"]).SCodigoUser);//Para Request API Reporteador
                            }

                            if (obj.SVariable == "Cod_Sucursal_Sesion")
                            {
                                txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace(obj.SVariable, ((objUsario)Session["usuarios"]).SCodSuc);
                                AgregarParametro(obj.SVariable, ((objUsario)Session["usuarios"]).SCodSuc);//Para Request API Reporteador
                            }


                            txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace(obj.SVariable, HttpContext.Current.Request.Form[j]);
                            AgregarParametro(obj.SVariable, HttpContext.Current.Request.Form[j]);//Para Request API Reporteador
                        }
                    }
                }
            }
            if (obj.STipo.Equals("Fechas"))
            {
                for (int j = 0; j < controles.Length; j++)
                {
                    if (!controles[j].ToUpper().StartsWith("__"))
                    {
                        if (controles[j].EndsWith(obj.SVariable))
                        {
                            txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace(obj.SVariable, "to_date('" + HttpContext.Current.Request.Form[j] + "','dd/MM/yyyy')");
                            AgregarParametro(obj.SVariable, Convert.ToDateTime(HttpContext.Current.Request.Form[j]).ToString("yyyy-MM-dd"));//Para Request API Reporteador
                        }
                    }
                }
            }
            if (obj.STipo.Equals("Fecha_Hora"))
            {
                for (int j = 0; j < controles.Length; j++)
                {
                    if (!controles[j].ToUpper().StartsWith("__"))
                    {
                        if (controles[j].EndsWith(obj.SVariable))
                        {
                            txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace(obj.SVariable, "to_date('" + HttpContext.Current.Request.Form[j] + "','dd/MM/yyyy HH24:MI')");
                            AgregarParametro(obj.SVariable, "to_date('" + HttpContext.Current.Request.Form[j] + "','dd/MM/yyyy HH24:MI')"); //Para Request API Reporteador
                        }
                    }
                }
            }
            if (obj.STipo.Equals("Combos"))
            {
                for (int j = 0; j < controles.Length; j++)
                {
                    if (!controles[j].ToUpper().StartsWith("__"))
                    {
                        if (controles[j].EndsWith(obj.SVariable))
                        {
                            txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace(obj.SVariable, "'" + HttpContext.Current.Request.Form[j] + "'");
                            AgregarParametro(obj.SVariable, HttpContext.Current.Request.Form[j]);//Para Request API Reporteador
                        }
                    }
                }
            }
            if (obj.STipo.Equals("Estaticas"))
            {
                for (int j = 0; j < controles.Length; j++)
                {
                    if (!controles[j].ToUpper().StartsWith("__"))
                    {
                        if (controles[j].EndsWith(obj.SVariable))
                        {
                            txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace(obj.SVariable, "'" + HttpContext.Current.Request.Form[j] + "'");
                            AgregarParametro(obj.SVariable, HttpContext.Current.Request.Form[j]);//Para Request API Reporteador
                        }
                    }
                }
            }
        }
        txtConEjecuRepor.Text = txtConEjecuRepor.Text.Replace("&", "");
        pnlAgregarControles.Visible = false;
    }
    protected void grdVariables_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtConsulta.Text += " " + ((TextBox)grdVariables.SelectedRow.FindControl("txtVariable")).Text;
    }
    protected void ddlReportes_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string ruta;
            ruta = null;
            string sSen = "SELECT RUTA FROM SIFV_OPCIONES_GENERADOR WHERE CODIGO_OPCION=" + ddlReportes.SelectedValue;
            DataSet dtSen = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL(sSen, out sError);
            if (sError.Length == 0)
            {
                ruta = dtSen.Tables[0].Rows[0]["RUTA"].ToString();

                if (ruta.Length != 0)
                {
                    Iframe5.Attributes.Add("src", ruta);
                    ModalPopupExtender6.Show();
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR REPORTES XML", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR REPORTES XML");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REPORTES XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REPORTES XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnPermisosUsuarios_Click(object sender, EventArgs e)
    {
        Iframe5.Attributes.Add("src", "PermisosUsuariosPopup.aspx");
        ModalPopupExtender6.Show();
    }
    protected void btnVariables_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "ParametrosVariablesReportePopup.aspx");
        ModalPopupExtender2.Show();
    }
    protected void btnRepEspeciales_Click(object sender, EventArgs e)
    {
        Iframe5.Attributes.Add("src", "ReportesEspeciales.aspx");
        ModalPopupExtender6.Show();
    }
    protected void grdReportes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            SINOMessageBox2.ShowMessage("Esta Seguro de **ELIMINAR** el Reporte...");
        }
    }
    protected void grdGrupos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            SINOMessageBox1.ShowMessage("Esta Seguro de **ELIMINAR** el Grupo y sus Reportes...");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        btnEliminarRegistros.Visible = false;
        btnEliminarGrupos.Visible = true;
        ModalPopupExtender5.Show();
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        btnEliminarRegistros.Visible = true;
        btnEliminarGrupos.Visible = false;
        ModalPopupExtender5.Show();
    }
    protected void btnEliminarGrupos_Click(object sender, EventArgs e)
    {
        if (txtClaveElimina.Text != "VIMASISTEM")
        {
            lblMensajeError.ForeColor = System.Drawing.Color.Red;
            lblMensajeError.Text = "La Clave No es Correcta...";
            ModalPopupExtender5.Show();
        }
        else
        {
            EliminarGrupos();
            CargarDatosGrupos();
            CargarReportes();

            lblMensajeError.Text = null;
            txtNomConsulta.Text = null;
            txtConsulta.Text = null;
            txtTituloConsulta.Text = null;
            txtOrden.Text = null;
        }
    }
    protected void btnEliminarRegistros_Click(object sender, EventArgs e)
    {
        if (txtClaveElimina.Text != "VIMASISTEM")
        {
            lblMensajeError.ForeColor = System.Drawing.Color.Red;
            lblMensajeError.Text = "La Clave No es Correcta...";
            ModalPopupExtender5.Show();
        }
        else
        {
            EliminarReportes();
            CargarReportes();

            lblMensajeError.Text = null;
            txtNomConsulta.Text = null;
            txtConsulta.Text = null;
            txtTituloConsulta.Text = null;
            txtOrden.Text = null;
        }
    }
    protected void btnSalirIngreClave_Click(object sender, EventArgs e)
    {
        lblMensajeError.Text = null;
        txtClaveElimina.Text = null;
    }
    protected void btnReporContables_Click(object sender, EventArgs e)
    {
        lblDireccion.Text = "GeneradorConsultasCompleto.aspx";
        Response.Redirect("SaldosProvision.aspx?Dir=" + lblDireccion.Text);
    }

    #region  
    ///reportes en formato pdf
    r2d2 r = new r2d2();
    private string watermark;

    private static Phrase FormatPageHeaderPhrase(string value)
    {
        return new Phrase(value, FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, new BaseColor(255, 0, 0)));
    }
    private static Phrase FormatHeaderPhrase(string value)
    {
        return new Phrase(value, FontFactory.GetFont(FontFactory.TIMES, 8, Font.UNDERLINE, new BaseColor(0, 0, 255)));
    }

    #region //sello de agua
    class PdfWriterEvents : IPdfPageEvent
    {
        string watermarkText = string.Empty;

        public PdfWriterEvents(string watermark)
        {
            watermarkText = "COOP. CREA LTDA.";
        }

        public void OnOpenDocument(PdfWriter writer, Document document) { }
        public void OnCloseDocument(PdfWriter writer, Document document) { }
        public void OnStartPage(PdfWriter writer, Document document)
        {
            float fontSize = 60;
            float xPosition = 350;
            float yPosition = 270;
            float angle = 45;
            try
            {
                PdfContentByte under = writer.DirectContentUnder;
                BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.EMBEDDED);
                under.BeginText();
                under.SetColorFill(BaseColor.LIGHT_GRAY);
                under.SetFontAndSize(baseFont, fontSize);
                under.ShowTextAligned(PdfContentByte.ALIGN_CENTER, watermarkText, xPosition, yPosition, angle);
                under.EndText();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
        }
        public void OnEndPage(PdfWriter writer, Document document) { }
        public void OnParagraph(PdfWriter writer, Document document, float paragraphPosition) { }
        public void OnParagraphEnd(PdfWriter writer, Document document, float paragraphPosition) { }
        public void OnChapter(PdfWriter writer, Document document, float paragraphPosition, Paragraph title) { }
        public void OnChapterEnd(PdfWriter writer, Document document, float paragraphPosition) { }
        public void OnSection(PdfWriter writer, Document document, float paragraphPosition, int depth, Paragraph title) { }
        public void OnSectionEnd(PdfWriter writer, Document document, float paragraphPosition) { }
        public void OnGenericTag(PdfWriter writer, Document document, Rectangle rect, String text) { }
    }
    #endregion

    #region //Numeración de Pagina
    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }

        #endregion

        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {

            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }
        }

        // write on end of each page
        int cont, suma;

        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(10));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(10));

        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }
    #endregion


    protected void btnArchivoPDF_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtConEjecuRepor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No Existe una Consulta...");
                return;
            }

            if (txtSeparador.Text.Trim().Length > 0)
            {
                string sSen = "select * from CONF_RESTRICCIONES_REPORTES";
                DataSet dtSen = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL(sSen, out sError);
                ArrayList arrayList = new ArrayList();
                foreach (DataRow dr in dtSen.Tables[0].Rows)
                    arrayList.Add(dr["nombre"]);
                Posicionar1();
                //remplazarCaracteres();
                if (!(new clsComun().RestriccionesSentencias(txtConsulta.Text.ToUpper(), arrayList)))
                {
                    OKMessageBox1.ShowMessage("No Se Puede Procesar restricciones", "ATENCIÓN");
                    return;
                }

                if (pnlAgregarControles.Visible)
                    RemplazoValoresConsulta();


                string sQl = txtConEjecuRepor.Text;
                int iPosI = 0, iPosF = 0;
                string sCadena = "";

                while (iPosF <= sQl.Length - 2)
                {
                    iPosF = sQl.IndexOf("PARTE", iPosI);
                    if (iPosF == -1)
                        iPosF = sQl.Length;
                    sCadena = sQl.Substring(iPosI, iPosF - iPosI);

                    dtPDF = (new clsGeneral((objGeneral)Session["servidor"])).CONSULTAS(((objUsario)Session["usuarios"]).SCodigoUser, lblCodigo.Text, lblCodOrden.Text, sCadena, out sError);

                    int Columnas = dtPDF.Tables[0].Columns.Count;

                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage("ERROR..." + sError);
                        return;
                    }

                    if (dtPDF.Tables != null && dtPDF.Tables.Count > 0)
                    {
                        if (dtPDF.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo de Texto...");
                            return;
                        }
                    }

                    try
                    {
                        iPosF = sQl.IndexOf('\n', iPosF + 1);
                        if (iPosF == -1)
                            break;
                        iPosI = iPosF + 1;
                    }
                    catch { }
                }




                clsTexto t = new clsTexto();
                string sIP = Request.UserHostAddress;
                string fic = r.pathTemp + @"temp\Generador_" + sIP + ".pdf";

                //********INICIO PDF*******
                System.IO.StringWriter sw = new System.IO.StringWriter();
                string html = sw.ToString();

                string pdfpath = Server.MapPath("PDFs");

                Document Doc = new Document(iTextSharp.text.PageSize.A4.Rotate(), 15, 15, 17, 17);
                Doc.AddAuthor("Juancar Barrera");
                Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

                //Doc.SetMargins.(40.0f, 40.0f, 90.0f, 60f);
                iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

                try
                {

                    PdfWriter writer = PdfWriter.GetInstance(Doc, new System.IO.FileStream(fic, System.IO.FileMode.Create));
                    Doc.AddKeywords("CLASIFICACION:confidencialcrea, privado, DLP");

                    PdfWriterEvents writerEvent = new PdfWriterEvents(watermark);
                    writer.PageEvent = writerEvent;       ///funcion para sello de agua
                    writer.PageEvent = new PDFFooter();   ///funcion para numeros de pagina
                    Doc.Open();
                    PdfContentByte cb = writer.DirectContent;



                    //Bottom left coordinates followed by width, height and radius of corners
                    //cb.RoundRectangle(30f, 675f, 580f, 50f, 20f);
                    //cb.Stroke();

                    //cb.Circle(120f, 520f, 20f);
                    //cb.Stroke();

                    //cb.MoveTo(118f, 520f);
                    //cb.LineTo(122f, 520f);
                    //cb.Stroke();
                    //cb.MoveTo(120f, 518f);
                    //cb.LineTo(120f, 522f);
                    //cb.Stroke();

                    int Columnas1 = dtPDF.Tables[0].Columns.Count;

                    Font letraTabla = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                    Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 16, Font.BOLD);
                    Font letravalorencabeza = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                    Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
                    Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

                    Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                    PdfPTable tcab = new PdfPTable(2);
                    tcab.WidthPercentage = 100;
                    tcab.TotalWidth = page.Width - 120;
                    tcab.HorizontalAlignment = 0;
                    float[] widthstcab = new float[] { .2f, .6f };
                    tcab.SetWidths(widthstcab);
                    //tcab.SpacingBefore = 5;
                    tcab.SpacingAfter = 5;

                    PdfPTable tNomReporte = new PdfPTable(1);
                    tNomReporte.WidthPercentage = 100;
                    tNomReporte.HorizontalAlignment = 0;


                    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                    imagen.BorderWidth = 0;
                    imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                    float percentage = 0.0f;
                    percentage = 100 / imagen.Width;
                    imagen.ScalePercent(percentage * 100);
                    imagen.ScaleAbsolute(90, 48);

                    PdfPCell celdaImg = new PdfPCell((imagen));
                    celdaImg.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;

                    tcab.AddCell(celdaImg);

                    PdfPCell cel = new PdfPCell(new Phrase("\n" + txtTituloConsulta.Text, letravalorencabeza));
                    cel.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cel.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab.AddCell(cel);

                    //PdfPCell celda1 = new PdfPCell((tNomReporte));
                    //celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                    //tNomReporte.AddCell(celda1);

                    //tcab.AddCell(celda1);

                    Doc.Add(tcab);


                    if (dtPDF.Tables[0] != null)
                    {
                        //Doc.NewPage();
                        //Doc.Add(FormatPageHeaderPhrase(dtPDF.Tables[0].TableName));



                        PdfPTable tcabecera = new PdfPTable(dtPDF.Tables[0].Columns.Count);
                        tcabecera.WidthPercentage = 100;
                        tcabecera.HorizontalAlignment = 0;
                        foreach (DataColumn column in dtPDF.Tables[0].Columns)
                        {
                            PdfPCell celdas = new PdfPCell(new Phrase(column.ColumnName, SubtitulosCabDet));
                            celdas.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdas.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdas.HorizontalAlignment = Element.ALIGN_CENTER;

                            tcabecera.AddCell(celdas);
                        }
                        tcabecera.HeaderRows = 1;  // this is the end of the table header
                        tcabecera.DefaultCell.BorderWidth = 1;


                        for (int rows = 0; rows < dtPDF.Tables[0].Rows.Count; rows++)
                        {
                            for (int column = 0; column < dtPDF.Tables[0].Columns.Count; column++)
                            {
                                PdfPCell celd = new PdfPCell(new Phrase(dtPDF.Tables[0].Rows[rows][column].ToString(), letraestado));
                                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                                tcabecera.AddCell(celd);
                            }
                        }
                        Doc.Add(tcabecera);
                    }
                }
                catch (Exception ex)
                {

                }

                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new System.IO.StringReader(html));
                Doc.Close();
                string path = fic;
                System.Net.WebClient client = new System.Net.WebClient();
                Byte[] buffer = client.DownloadData(path);

                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                    Response.TransmitFile(path);
                }
            }
            else
                OKMessageBox1.ShowMessage("Debe Tener Un Separador por lo Menos", "ATENCIÓN");
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    #endregion

    // Método para agregar parámetros al diccionario global
    protected void AgregarParametro(string clave, object valor)
    {
        // Limpiar los nombres de las claves quitando los &
        string claveLimpia = clave.Replace("&", "");
        parametros[claveLimpia] = valor;
    }

    // Método para construir el JSON final
    protected string ConstruirJsonRequest(out int codigoReporte)
    {
        codigoReporte = 0;
        objUsario objUser = (objUsario)Session["usuarios"];
        clsGeneral procGeneral = new clsGeneral((objGeneral)Session["servidor"]);

        try
        {
            var requestJson = new Dictionary<string, object>
            {
                { "cod_reporte", codigoReporte },
                { "cod_grupo", int.Parse( lblCodGrupo.Text) },
                { "orden", int.Parse(lblCodOrden.Text) },
                { "formato", 1 }
            };

            // Agregar los parámetros dinámicos al JSON
            foreach (var parametro in parametros)
            {
                requestJson[parametro.Key] = parametro.Value;
            }

            // Convertir a JSON
            string jsonAux = JsonConvert.SerializeObject(requestJson, Formatting.Indented);

            // Insertar en la tabla de auditoría
            Boolean insertAudi = procGeneral.InsertAudiConsulasReporteadorApi(objUser.SCodigoUser, lblCodGrupo.Text, lblCodOrden.Text, objUser.SNombreMaquina, jsonAux, txtTituloConsulta.Text, out codigoReporte);
            log.Info("insertAudi: " + insertAudi + " - codigoReporte: " + codigoReporte);

            if (insertAudi)
            {
                // Deserializar a un diccionario
                Dictionary<string, object> jsonObject = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonAux);

                // Modificar el valor de cod_reporte
                jsonObject["cod_reporte"] = codigoReporte;

                // Convertir de nuevo a JSON
                string nuevoJsonString = JsonConvert.SerializeObject(jsonObject, Formatting.None);

                return nuevoJsonString;
            }

            return null;
        }
        catch (Exception ex)
        {
            log.Error("Exception insert audi: " + ex.Message);
            OKMessageBox1.ShowMessage("Error al construir el JSON de la petición: " + ex.Message, "Generar Reporte API");
            return null;
        }
    }

    protected void GetReportApi()
    {
        int codigoReporte;
        string jsonRequest = this.ConstruirJsonRequest(out codigoReporte);

        if (jsonRequest == null)
        {
            OKMessageBox1.ShowMessage("Error al construir el JSON de la petición.", "Generar Reporte API");
            return;
        }

        string messageApi = clsComun.GetDocumentReportApi((objGeneral)Session["servidor"], jsonRequest, codigoReporte);

        if (!String.IsNullOrEmpty(messageApi))
        {
            OKMessageBox1.ShowMessage(messageApi, "Generar Reporte API");
            return;
        }
    }
}

class RespApiReport
{
    public string error
    {
        get; set;
    }
}

class clsObjetoItems
{
    string sNombre, sVariable, sTipo, sConsulta, iPos;

    public clsObjetoItems(string pNombre, string pVariable, string pTipo, string pConsulta, string pPos)
    {
        sNombre = pNombre;
        sVariable = pVariable;
        sTipo = pTipo;
        sConsulta = pConsulta;
        iPos = pPos;
    }
    public string IPos
    {
        get { return iPos; }
        set { iPos = value; }
    }
    public string SNombre
    {
        get { return sNombre; }
        set { sNombre = value; }
    }
    public string SVariable
    {
        get { return sVariable; }
        set { sVariable = value; }
    }
    public string STipo
    {
        get { return sTipo; }
        set { sTipo = value; }
    }
    public string SConsulta
    {
        get { return sConsulta; }
        set { sConsulta = value; }
    }
}

