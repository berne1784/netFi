using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Collections.Specialized;
using Neodynamic.SDK.Web;
using System.Diagnostics;
using CapaDeDatosCredito;


public partial class Incorporar_AsignacionOficialCobranza : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sCodigoS = ((objUsario)Session["usuarios"]).SCodSuc;
            string sCodigoE = ((objUsario)Session["usuarios"]).SCodigoEmp;

            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosAgencia(sCodigoE, sCodigoS, "F", out sError);

            cmbEstadoCon.DataTextField = "nombres";
            cmbEstadoCon.DataValueField = "codigo_usuario";
            cmbEstadoCon.DataSource = dt.Tables[1];
            cmbEstadoCon.DataBind();

            txtCodOfiCob.Text = cmbEstadoCon.SelectedValue.ToString();


            txtFechaI_CalendarExtender.SelectedDate = DateTime.Today;
            txtFechaF_CalendarExtender.SelectedDate = DateTime.Today;
        }


    }


    /*/////////////////////////////////////////////////////////////////////////////////////////////////////////////
     /////////////////////////////////PERMITE CARGAR LOS DATOS/////////////////////////////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////////////////////////////*/
    protected void CargarDatosCredito()
    {
        string cod1 = "0", cod2 = "0";

        try
        {
            txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
            DateTime f1 = txtFechaI_CalendarExtender.SelectedDate.Value;
            txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
            DateTime f2 = txtFechaF_CalendarExtender.SelectedDate.Value;
            string sPvError, sMensaje;
            if (txtCodigoI.Text.Trim().Length > 0)
                cod1 = txtCodigoI.Text;
            if (txtCodigoF.Text.Trim().Length > 0)
                cod2 = txtCodigoF.Text;
            dtCredito.controlpagaresDataTable dtP = new dtCredito.controlpagaresDataTable();
            DataSet DS = (new clsSolicitudCredito((objGeneral)Session["servidor"])).Cargar_CONSULTA_CREDITO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                        f1.ToString(clsVariables.SFormatoFecha), f2.ToString(clsVariables.SFormatoFecha), cod1, cod2, out sPvError, out sMensaje, out sError);

            grdDatos.DataSource = DS.Tables[0];
            grdDatos.DataBind();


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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar los datos de crédito" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception :  CARGAR DATOS CREDITO");
        }

    }
    /*////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/



    /*/////////////////////////////////////////////////////////////////////////////////////////////////////////////
     /////////////////////////////////PERMITE GUARDAR EL OFICIAL DE COBRANZA///////////////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////////////////////////////*/
    DataTable dt = new DataTable();
    protected void GrabarOfiCobranza()
    {
        //DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Pn_numero_credito", typeof(string)));
        dt.Columns.Add(new DataColumn("pn_codigo_usuario", typeof(string)));
        dt.Columns.Add(new DataColumn("pn_codigo_usuario_cob", typeof(string)));

        try
        {

            for (int i = 0; i < grdDatos.Rows.Count; i++)
            {
                if (((CheckBox)grdDatos.Rows[i].FindControl("chkSeleccion")).Checked)
                {

                    string NumCre = ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text;
                    string CodUsu = ((objUsario)Session["usuarios"]).SCodigoUser;
                    string CodUsuCob = txtCodOfiCob.Text;

                    dt.Rows.Add(NumCre, CodUsu, CodUsuCob);
                }
            }

            string sPVError, sMensaje;
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).Grabar_OFICIAL_COBRANZA(dt, out sPVError, out sMensaje, out sError))
            {
                if (sPVError.Trim().Length > 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GRABAR OFICIAL COBRANZA");
                    lblMenGra.ForeColor = System.Drawing.Color.Red;
                    lblMenGra.Text = sPVError;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    lblMenGra.ForeColor = System.Drawing.Color.Green;
                    lblMenGra.Text = sMensaje;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GRABAR OFICIAL COBRANZA");
            }
        }
        catch (Exception ex)
        {
            lblMenGra.ForeColor = System.Drawing.Color.Red;
            lblMenGra.Text = sError;

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de grabar el oficial de cobranza." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception :  GRABAR OFICIAL COBRANZA");
        }

    }
    /*////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/




    protected void cmdProcesar_Click(object sender, EventArgs e)
    {
        CargarDatosCredito();
        btnGrabarOfiCobra.Enabled = true;
        lblMenGra.Text = null;
    }
    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void txtCodigoInst_TextChanged(object sender, EventArgs e)
    {

    }
    protected void cmbInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void cmbEstados_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {

    }
    protected void cmbEstadoCon_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodOfiCob.Text = cmbEstadoCon.SelectedValue.ToString();

    }

    protected void btnGrabarOfiCobra_Click(object sender, EventArgs e)
    {
        GrabarOfiCobranza();
        CargarDatosCredito();


        //int aux = 0;
        //for (int i = 0; i < grdDatos.Rows.Count; i++)
        //{
        //    //aux = aux + 1;
        //    string nc1 = ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text;
        //    if (i < dt.Rows.Count)
        //    {
        //        string nc2 = dt.Rows[i]["Pn_numero_credito"].ToString();
        //    }

        //}

    }


}