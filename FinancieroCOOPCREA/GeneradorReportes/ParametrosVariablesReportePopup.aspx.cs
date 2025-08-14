using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using CapaDeValidacion;

public partial class ParametrosVariablesReporte : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ParametrosVariablesReporte";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Listar();
            Nuevo();

        }
    }

    void Listar()
    {
        DataSet dt = (new clsParametrosVariables((objGeneral)Session["servidor"])).CargarDatosParametrosVariables("0", "", out sError);
        grdDatos.DataSource = dt.Tables[0];
        grdDatos.DataBind();
    }

    void Nuevo()
    {
        int num;
        txtCodigo.Text = "NEW";
        txtEtiqueta.Text = "";
        txtNomVariable.Text = "";
        ddlTipoVariable.SelectedIndex = 0;
        ddlTipoVariable_SelectedIndexChanged(null, null);
        txtConsulta.Text = "";
        Panel1.Visible = false;

        try
        {
            num = grdDatos.Rows.Count;
            txtOrden.Text = num.ToString();
        }
        catch
        {
            txtOrden.Text = "0";
        }
    }

    void Grabar()
    {
        string sCod, sMensaje;
        decimal sOrden = 0;
        sOrden = Convert.ToDecimal(txtOrden.Text);
        if (ddlTipoVariable.Text.Equals("Estaticas"))
        {
            Boolean ban = false;
            for (int i = 0; i < Panel1.Controls.Count; i++)
                if (Panel1.Controls[i].GetType().Name.Equals("Label"))
                    if (((Label)Panel1.Controls[i]).Text.Equals("&&" + txtNomVariable.Text + "&&"))
                    {
                        ban = true;
                        break;
                    }
            if (!ban)
            {
                OKMessageBox1.ShowMessage("La Variable no esta en la Lista Verificar", "ATENCION");
                return;
            }
        }

        if ((new clsParametrosVariables((objGeneral)Session["servidor"])).GrabarDatosParametrosVariables(txtCodigo.Text, txtEtiqueta.Text, txtNomVariable.Text,
                                                                                        ddlTipoVariable.Text, txtConsulta.Text, sOrden, "GRABAR",
                                                                                        out sCod, out sMensaje, out sError))
        {
            txtCodigo.Text = sCod;
            OKMessageBox1.ShowMessage(sMensaje);
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS VARIABLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DATOS VARIABLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        Listar();
    }

    void Eliminar()
    {
        string sCod, sMensaje;
        try
        {
            if ((new clsParametrosVariables((objGeneral)Session["servidor"])).GrabarDatosParametrosVariables(txtCodigo.Text, "", "", "", "", 0, "ELIMINAR",
                                                                                                    out sCod, out sMensaje, out sError))
            {
                txtCodigo.Text = sCod;
                OKMessageBox1.ShowMessage(sMensaje);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS VARIABLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DATOS VARIABLES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            Listar();
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS VARIABLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR DATOS VARIABLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ProbarConsulta()
    {
        try
        {
            grdProbar.DataSource = (new DataTable("ff"));
            DataSet dt = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL((new clsComun()).RemplazarValores(txtConsulta.Text), out sError);
            grdProbar.DataSource = dt.Tables[0];
            grdProbar.DataBind();
            Panel4.Visible = true;
            lblError.Text = "";
        }
        catch
        {
            lblError.Visible = true;
            Panel4.Visible = false;
            lblError.ForeColor = System.Drawing.Color.Red;
            lblError.Text = sError;
        }
    }
    protected void ddlTipoVariable_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlTipoVariable.Text.Equals("Combos"))
        {
            TabCon2.Visible = true;
            TabCon2.Tabs[1].Visible = false;
        }
        else
        {
            TabCon2.Visible = false;
        }
    }
    protected void btnVariables_Click(object sender, EventArgs e)
    {
        Panel1.Visible = true;
    }
    protected void btnCerrar_Click(object sender, EventArgs e)
    {
        Panel1.Visible = false;
    }


    protected void LinkbtnCodPeriodo_Click(object sender, EventArgs e)
    {
        txtNomVariable.Text = Label4.Text.Substring(2, Label4.Text.Length - 4);
    }
    protected void LinkbtnCodEmpresa_Click(object sender, EventArgs e)
    {
        txtNomVariable.Text = Label5.Text.Substring(2, Label5.Text.Length - 4);
    }
    protected void grdDatos_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodigo.Text = ((TextBox)grdDatos.SelectedRow.FindControl("txtCod")).Text;
        DataSet dt = (new clsParametrosVariables((objGeneral)Session["servidor"])).CargarDatosParametrosVariables("0", lblCodigo.Text, out sError);


        txtCodigo.Text = dt.Tables[0].Rows[0]["codigo"].ToString();
        txtEtiqueta.Text = dt.Tables[0].Rows[0]["etiqueta"].ToString();
        txtNomVariable.Text = dt.Tables[0].Rows[0]["nombre_variable"].ToString();
        if (dt.Tables[0].Rows[0]["tipo_variable"].ToString().Equals("Textos"))
            ddlTipoVariable.SelectedIndex = 0;
        if (dt.Tables[0].Rows[0]["tipo_variable"].ToString().Equals("Numeros"))
            ddlTipoVariable.SelectedIndex = 1;
        if (dt.Tables[0].Rows[0]["tipo_variable"].ToString().Equals("Fechas"))
            ddlTipoVariable.SelectedIndex = 2;
        if (dt.Tables[0].Rows[0]["tipo_variable"].ToString().Equals("Combos"))
            ddlTipoVariable.SelectedIndex = 3;
        if (dt.Tables[0].Rows[0]["tipo_variable"].ToString().Equals("Estaticas"))
            ddlTipoVariable.SelectedIndex = 4;
        txtConsulta.Text = dt.Tables[0].Rows[0]["consulta"].ToString();
        txtOrden.Text = dt.Tables[0].Rows[0]["orden"].ToString();
        Panel1.Visible = false;
        ddlTipoVariable_SelectedIndexChanged(null, null);
    }
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Nuevo();
    }
    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        if (ddlTipoVariable.SelectedIndex != 3 || ddlTipoVariable.SelectedIndex != 4)
        {
            if (txtEtiqueta.Text.Length != 0 && txtNomVariable.Text.Length != 0)
            {

                Grabar();
            }

            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la ETIQUETA y el NOMBRE DE LA VARIABLE...", "ATENCION");
            }
        }
        else
        {
            if (txtEtiqueta.Text.Length != 0 && txtNomVariable.Text.Length != 0 && txtConsulta.Text.Length != 0)
            {
                Grabar();
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la ETIQUETA, NOMBRE DE LA VARIABLE y la CONSULTA...", "ATENCION");
            }
        }

    }
    protected void lnkbtnCodPeriodo_Click(object sender, EventArgs e)
    {
        txtConsulta.Text += lblCodPeriodo.Text.Substring(1, lblCodPeriodo.Text.Length - 2);
    }
    protected void btnProbar_Click(object sender, EventArgs e)
    {
        if (txtConsulta.Text.Length != 0)
        {
            ProbarConsulta();
            TabCon2.Tabs[1].Visible = true;
            TabCon2.ActiveTabIndex = 1;
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la CONSULTA...", "ATENCION");
        }
    }
    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        Eliminar();
        Nuevo();
    }
}