using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDeDatosCaja;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C20_F_PAR_CARGA_CHEQUES";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            lblOfiOrigen.Text = objUse.SNomSuc;
            lblSucOrigen.Text = objUse.SNomAge;

            DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
            ddlSucDestino.DataTextField = "descripcion";
            ddlSucDestino.DataValueField = "codigo_sucursal";
            ddlSucDestino.DataSource = dt.Tables[0];
            ddlSucDestino.DataBind();
            ddlSucDestino.Enabled = false;
            ddlSucDestino.SelectedValue = objUse.SCodSuc;
            ddlSucDestino_SelectedIndexChanged(null, null);
            //txtSucDestinoCod.Text = dt.Tables[0].Rows[0][0].ToString();
            



            dt = (new clsInformacion(objGen)).retCheqPagosSucursal(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
            ddlNomBanco.DataTextField = "BAN_SRS";
            ddlNomBanco.DataValueField = "BAN_CODIGO";
            ddlNomBanco.DataSource = dt.Tables[0];
            ddlNomBanco.DataBind();
            ViewState.Add("bancocuenta", dt.Tables[0]);
            ddlNomBanco_SelectedIndexChanged(null, null);

            lblchequeselec.Text = "";

        }
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
    }
    protected void ddlOfiDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, txtSucDestinoCod.Text, "F",out sError);
            //txtSucDestinoCod.Text = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][0].ToString();
            txtOfiDestinoCod.Text = ddlOfiDestino.SelectedValue;


        }
        catch
        {
           // lblMensaje.Text = sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS AGENCIA ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : CARGAR DATOS AGENCIA " + sError;

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void ddlNomBanco_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodBanco.Text = ddlNomBanco.SelectedValue;
            txtNumCuenta.Text = ((DataTable)ViewState["bancocuenta"]).Rows[ddlNomBanco.SelectedIndex]["ban_cta"].ToString();
            DataSet dt = (new clsCheques((objGeneral)Session["servidor"])).CargarChequesSecuencia(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodBanco.Text, out sError);
            cmbSecuencia.DataValueField = "SECUENCIA_ID";
            cmbSecuencia.DataTextField = "SECUENCIA_ID";
            cmbSecuencia.DataSource = dt.Tables[0];
            cmbSecuencia.DataBind();
        }
        catch (Exception ex)
        {
           // lblMensaje.Text = "" + ex + "OBTENER BANCO";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : OBTENER BANCO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : OBTENER BANCO " +ex;

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void ddlSucDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal("1", out sError);
            string sCodigo = ddlSucDestino.SelectedValue.ToString();
            txtSucDestinoCod.Text = ddlSucDestino.SelectedValue;//dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][0].ToString();

            dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, sCodigo,"F", out sError);
            ddlOfiDestino.DataTextField = "descripcion";
            ddlOfiDestino.DataValueField = "codigo_agencia";
            ddlOfiDestino.DataSource = dt.Tables[0];
            ddlOfiDestino.DataBind();
            //txtOfiDestinoCod.Text = dt.Tables[0].Rows[0][0].ToString();
            ddlOfiDestino_SelectedIndexChanged(null, null);


            //traeCheques();

            
        }
        catch
        {
            //lblMensaje.Text = sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : CARGAR DATOS AGENCIA";

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void cmdTrae_Click(object sender, EventArgs e)
    {
        DataSet dt = (new clsCheques((objGeneral)Session["servidor"])).CargarChequesRetiros(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodBanco.Text, cmbSecuencia.SelectedValue.ToString(), out sError);
        txtNumCuenta.Text = dt.Tables[0].Rows[0]["cuenta_banco"].ToString();
        txtRangoInicio.Text = dt.Tables[0].Rows[0]["rango_desde_ch"].ToString();
        txtRangoFinal.Text = dt.Tables[0].Rows[0]["rango_hasta_ch"].ToString();
        grdCheques.DataSource = dt.Tables[1];
        grdCheques.DataBind();
        if (dt.Tables[0].Rows.Count>0)
        {
            txtRangoInicio.Enabled = false;
            txtRangoFinal.Enabled = false;
        }
       
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        //DataTable dt = new DataTable("cheque");
        //dt.Columns.Add("numero");
        //dt.Columns.Add("fecha");
        //for (int i = 0; i < grdCheques.Rows.Count; i++)
        //{
        //    DataRow dw = dt.NewRow();
        //    dw["numero"] = grdCheques.Rows[i].Cells[0].Text;
        //    dw["fecha"] = grdCheques.Rows[i].Cells[1].Text;
        //    dt.Rows.Add(dw);
        //}
        if (txtRangoInicio.Text.Trim().Length == 0)
        {
            lblMensaje.Text = "Rango de Inicio en Blanco";
            return;
        }
        if (txtRangoFinal.Text.Trim().Length == 0)
        {
            lblMensaje.Text = "Rango de Final en Blanco";
            return;
        }
        string sSecuencia, sPVError;
        if ((new clscheque((objGeneral)Session["servidor"])).GrabarCheques(((objUsario)Session["usuarios"]).SCodigoEmp, txtRangoInicio.Text, txtRangoFinal.Text,
                        txtCodBanco.Text, txtNumCuenta.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtSucDestinoCod.Text,
                        txtOfiDestinoCod.Text, ((objUsario)Session["usuarios"]).SCodigoUser, DateTime.Today.ToString(clsVariables.SFormatoFecha), "GRABAR",
                        out sSecuencia, out sPVError, out sError))
        {
            if (sPVError.Trim().Length > 0)
                lblMensaje.Text = sPVError;
            else
            {
                lblMensaje.Text = "Grabo Exitosamente";
                ddlNomBanco_SelectedIndexChanged(null, null);
                cmbSecuencia.SelectedValue = sSecuencia;
                cmdTrae_Click(null, null);
            }
        }
        else
            lblMensaje.Text = sError;
    }

    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/retiroCheques.aspx");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//COMPROBANTE

        string sSecuencia, sPVError;
        if ((new clscheque((objGeneral)Session["servidor"])).GrabarCheques(((objUsario)Session["usuarios"]).SCodigoEmp, lblchequeselec.Text, lblchequeselec.Text,
                        txtCodBanco.Text, txtNumCuenta.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtSucDestinoCod.Text,
                        txtOfiDestinoCod.Text, ((objUsario)Session["usuarios"]).SCodigoUser, DateTime.Today.ToString(clsVariables.SFormatoFecha), "ELIMINAR",
                        out sSecuencia, out sPVError, out sError))
        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR CHEQUES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR CHEQUES");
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
                OKMessageBox1.ShowMessage("Eliminado Exitosamente");
                DataSet dt = (new clsCheques((objGeneral)Session["servidor"])).CargarChequesRetiros(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodBanco.Text, cmbSecuencia.SelectedValue.ToString(), out sError);

                grdCheques.DataSource = dt.Tables[1];
                grdCheques.DataBind();

            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR CHEQUES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR CHEQUES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCheques_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblchequeselec.Text = grdCheques.Rows[rowNum].Cells[1].Text;

                SINOMessageBox1.ShowMessage("Esta segúro de Eliminar el Cheque Nro." + lblchequeselec.Text + " Institución: " + ddlNomBanco.SelectedItem.Text);
                
         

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

        
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR");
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
}