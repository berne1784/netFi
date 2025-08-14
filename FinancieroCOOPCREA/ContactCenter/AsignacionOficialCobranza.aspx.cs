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
using CapaDeDatosContactCenter;
using CapaDeValidacion;

public partial class Incorporar_AsignacionOficialCobranza : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI; 
    const string CODIGO_OPCION = "D11_F_CRE_ASIGNA_OFI";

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
            TabContainer2.ActiveTabIndex = 0;
            string sPV_Error;

            string sCodigoS = ((objUsario)Session["usuarios"]).SCodSuc;
            string sCodigoE = ((objUsario)Session["usuarios"]).SCodigoEmp;

            DataSet dt = (new clsContactCenter((objGeneral)Session["servidor"]))._ListaUsuarioOfiCob(sCodigoE, sCodigoS, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    cmbEstadoCon.DataTextField = "nombres";
                    cmbEstadoCon.DataValueField = "codigo_usuario";
                    cmbEstadoCon.DataSource = dt.Tables[0];
                    cmbEstadoCon.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: USUARIOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: USUARIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: USUARIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            txtCodOfiCob.Text = cmbEstadoCon.SelectedValue.ToString();


            txtFechaI_CalendarExtender.SelectedDate = DateTime.Today;
            txtFechaF_CalendarExtender.SelectedDate = DateTime.Today;

            // Asignacion Masiva
            ddlOfiCobOrigen.DataTextField = "nombres";
            ddlOfiCobOrigen.DataValueField = "codigo_usuario";
            ddlOfiCobOrigen.DataSource = dt.Tables[0];
            ddlOfiCobOrigen.DataBind();
            txtOfiCobOrigen.Text = ddlOfiCobOrigen.SelectedValue.ToString();

            ddlOfiCobDestino.DataTextField = "nombres";
            ddlOfiCobDestino.DataValueField = "codigo_usuario";
            ddlOfiCobDestino.DataSource = dt.Tables[0];
            ddlOfiCobDestino.DataBind();
            txtOfiCobDestino.Text = ddlOfiCobDestino.SelectedValue.ToString();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR DATOS CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + " linea - " + linea, "Exception: CARGAR DATOS CREDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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
            if ((new clsContactCenter((objGeneral)Session["servidor"])).ActualizarOfiCob(dt, out sPVError, out sError))
            {
                if (sPVError.Trim().Length > 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GRABAR OFICIAL COBRANZA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMenGra.ForeColor = System.Drawing.Color.Red;
                        lblMenGra.Text = sMensajeAUDI;

                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR OFICIAL COBRANZA");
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
                    OKMessageBox1.ShowMessage("La actualización se realizo exitosamente.");
                    lblMenGra.ForeColor = System.Drawing.Color.Green;
                    lblMenGra.Text = "La actualización se realizo exitosamente.";
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GRABAR OFICIAL COBRANZA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR OFICIAL COBRANZA");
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
            lblMenGra.ForeColor = System.Drawing.Color.Red;
            lblMenGra.Text = sError;

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GRABAR OFICIAL COBRANZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + " Linea - " + linea, "Exception : GRABAR OFICIAL COBRANZA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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
    protected void ddlOfiCobOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtOfiCobOrigen.Text = ddlOfiCobOrigen.SelectedValue.ToString();

    }
    protected void ddlOfiCobDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtOfiCobDestino.Text = ddlOfiCobDestino.SelectedValue.ToString();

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
    
    protected void btnGuardarAsignacionMasiva_Click(object sender, EventArgs e)
    {
        AsignacionMasiva();
    }

    protected void AsignacionMasiva ()
    {
        // 2 --cobranzas
        string codigoBandeja = "2";

        try
        {
            string sPVError, sError;
            if ((new clsContactCenter((objGeneral)Session["servidor"])).AsignacionMasiva(((objUsario)Session["usuarios"]).SCodigoUser, codigoBandeja, ddlOfiCobOrigen.SelectedValue.ToString(),
                    ddlOfiCobDestino.SelectedValue.ToString(), out sPVError, out sError))
            {
                if (sPVError.Trim().Length > 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GRABAR ASIGNACION MASIVA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMenGra.ForeColor = System.Drawing.Color.Red;
                        lblMenGra.Text = sMensajeAUDI;

                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR OFICIAL COBRANZA");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GRABAR ASIGNACION MASIVA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMenGra.ForeColor = System.Drawing.Color.Red;
                        lblMenGra.Text = sMensajeAUDI;

                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR OFICIAL COBRANZA");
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
                OKMessageBox1.ShowMessage(sError, "ERROR : GRABAR ASIGNACION MASIVA");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : ASIGNACION MASIVA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + " linea : " + linea, "Exception :  ASIGNACION MASIVA");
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