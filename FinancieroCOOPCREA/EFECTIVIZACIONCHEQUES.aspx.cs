using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C10_F_CAJ08_ECH";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            try
            {
                rblbuscar_SelectedIndexChanged(null, null);
                cargaMonedaCodigo();
            }
            catch (Exception)
            {
                OKMessageBox.ShowMessage("No tengo Cheques Registrados", "Aviso");
                cmdEfectiviza.Enabled = false;
            }
            txtEfectivizaTotal.Attributes.Add("readonly", "readonly");
            txtEfectivizaTotal.Attributes.Add("style", "TEXT-ALIGN: right");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
            ddlSucursal.DataTextField = "descripcion";
            ddlSucursal.DataValueField = "codigo_sucursal";
            ddlSucursal.DataSource = dt.Tables[0];
            ddlSucursal.DataBind();            
            txtcodigo_sucursal.Text = dt.Tables[0].Rows[0][0].ToString();           
            
        }
    }

    private void cargaMonedaCodigo()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
        cmbMoneda.DataSource = dti.Tables[0];
        cmbMoneda.DataTextField = "descripcion_moneda";
        cmbMoneda.DataValueField = "CODIGO_MONEDA";
        cmbMoneda.DataBind();
        cmbMoneda_TextChanged(null, null);
    }


    private DataTable tablaCheque(string scod_sucursal)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dti = (new clsInformacion(objGen)).recuperaChequesEfe(objUse.SCodigoEmp, objUse.SCodAge, scod_sucursal, out sError);
        return dti.Tables[0];
    }

    protected void ChkCheque_CheckedChanged(object sender, EventArgs e)
    {//cheques seleccionados se suman      
        float toto = 0;
        for (int i = 0; i < grdEfectiviza.Rows.Count; i++)
        {
            if (((CheckBox)grdEfectiviza.Rows[i].FindControl("ChkCheque")).Checked == true)
            {
                float n = float.Parse(((Label)grdEfectiviza.Rows[i].FindControl("lblValorGRD")).Text);
                toto = toto + n;
                grdEfectiviza.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
            else
            {
                grdEfectiviza.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }

        r2d2 r = new r2d2();

        txtEfectivizaTotal.Text = r.solo(toto.ToString(), ".");
    }

    protected void cmdEfectiviza_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtCheques = new DataTable();

            dtCheques.Columns.Add("CODIGO_MONEDA");
            dtCheques.Columns.Add("CODIGO_BANCO");
            dtCheques.Columns.Add("PECH_CODIGO");
            dtCheques.Columns.Add("NUMERO_CUENTA");
            dtCheques.Columns.Add("NUMERO_CHEQUE");
            dtCheques.Columns.Add("VALOR");
            dtCheques.Columns.Add("CODIGO_ACT_FINANCIERA");
            dtCheques.Columns.Add("CODIGO_PRODUCTO");
            dtCheques.Columns.Add("CODIGO_TRANSACCION");
            dtCheques.Columns.Add("CODIGO_CONCEPTO");
            dtCheques.Columns.Add("CODIGO_MOVIMIENTO");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            for (int i = 0; i < grdEfectiviza.Rows.Count; i++)
            {
                if (((CheckBox)grdEfectiviza.Rows[i].FindControl("ChkCheque")).Checked == true)
                {
                    DataRow dw = dtCheques.NewRow();

                    dw["CODIGO_MONEDA"] = "1";
                    dw["CODIGO_BANCO"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblCodigoBancoGRD")).Text;
                    dw["PECH_CODIGO"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblPechDiasDeGRD")).Text;
                    dw["NUMERO_CUENTA"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblNumeroCuentaGRD")).Text;
                    dw["NUMERO_CHEQUE"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblNumeroChequeGRD")).Text;
                    dw["VALOR"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblValorGRD")).Text;
                    dw["CODIGO_ACT_FINANCIERA"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblCodigoActFinancieraGRD")).Text;
                    dw["CODIGO_PRODUCTO"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblCodigoProductoGRD")).Text;
                    dw["CODIGO_TRANSACCION"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblNumeroTransaccionGRD")).Text;
                    dw["CODIGO_CONCEPTO"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblCodigoConceptoGRD")).Text;
                    dw["CODIGO_MOVIMIENTO"] = ((Label)grdEfectiviza.Rows[i].FindControl("lblCodigoMovimientoGRD")).Text;

                    dtCheques.Rows.Add(dw);
                }
            }

            string sPVError = "";
            string sNTrax = "";

            if (dtCheques.Rows.Count == 0)
            {
                OKMessageBox.ShowMessage("No se ha seleccionado ningun cheque.");
                return;
            }

            if ((new clsTransaccion((objGeneral)Session["servidor"])).efectivizaChequess(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, txtEfectivizaTotal.Text, objUse.SCodigoUser,
                                                                                         dtCheques, out sNTrax, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox.ShowMessage("La Efectivización se ha realizado correctamente.");

                    grdEfectiviza.DataSource = null;
                    grdEfectiviza.DataBind();
                    rblbuscar_SelectedIndexChanged(null, null);
                    //grdEfectiviza.DataSource = tablaCheque("0");
                    //grdEfectiviza.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  GUARDAR");
                        return;
                    }
                    else
                    {
                        OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR");
                    return;
                }
                else
                {
                    OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EFECTIVIZAR CHEQUES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox.ShowMessage(sMensajeAUDI, "Exception :  EFECTIVIZAR CHEQUES ");
                return;
            }
            else
            {
                OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {//auxiliar postback
        string sel = Request.Form["rbsel"];
        DataTable tg=null;
        if (this.rblbuscar.SelectedValue == "1")//todas
            {
                 tg = tablaCheque("0");
            }
            else// por sucursal
            {
                 tg = tablaCheque(ddlSucursal.SelectedValue);
            }

        
        for (int i = 0; i < grdEfectiviza.Rows.Count; i++)
        {
            if (sel.Equals(tg.Rows[i]["CODIGO_MOVIMIENTO"].ToString()))
            {
                txtNumCuenta.Text = tg.Rows[i]["NUMERO_CUENTA"].ToString();
                txtCodSocio.Text = tg.Rows[i]["CODIGO_SOCIO"].ToString();
                txtNombreSocio.Text = tg.Rows[i]["NOMBRES"].ToString();
                txtNumIdentificacion.Text = tg.Rows[i]["MCLI_NUMERO_ID"].ToString();

            }
        }

    }
    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
            lblMenMoneda.Text = "";
            tablaCheque("0");
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda0.Focus();

        }
    }
   

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//LOGICA DE IMPRESIÓN AQUÍ


    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
    }



    protected void ddlSucursal_TextChanged(object sender, EventArgs e)
    {
        txtcodigo_sucursal.Text = ddlSucursal.SelectedValue.ToString();
        grdEfectiviza.DataSource = tablaCheque(ddlSucursal.SelectedValue.ToString());
        grdEfectiviza.DataBind();
    }


    protected void rblbuscar_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (this.rblbuscar.SelectedValue == "1")//todas
        {
            txtcodigo_sucursal.Visible = false;
            ddlSucursal.Visible = false;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];            
            grdEfectiviza.DataSource = tablaCheque("0");
            grdEfectiviza.DataBind();
        }
        else
        {
            txtcodigo_sucursal.Visible = true;
            ddlSucursal.Visible = true;           
            grdEfectiviza.DataSource = tablaCheque(ddlSucursal.SelectedValue.ToString()); //dti.Tables[0];
            grdEfectiviza.DataBind();
        }
    }
}
