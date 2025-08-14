using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeValidacion;
//using Microsoft.Reporting.WebForms;

/// <summary>
/// ///////AUTOR: J.CHACHO
/// </summary>

public partial class Default3 : System.Web.UI.Page
{
    string sError = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C4_F_PAR_ENTREGA_CERT_DEPOSITO" +
        "";

    DataTable dtt;

    protected void Page_Load(object sender, EventArgs e)
    {//Entrega certificados de deposito
        lblMensaje.Text = Request.UserHostAddress;

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            try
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
                ddlOfiDestino_SelectedIndexChanged(null, null);

                txtOfiDestinoCod.Text = dt.Tables[0].Rows[0][0].ToString();

                generatrix();

                cmdImprimir.Attributes.Add("style", "Display:none;");

            }
            catch
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + "Tipo: " + " ERROR : DATOS SUCURSAL";

                    return;
                }
                else
                {
        
                    lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
    }


    private DataTable generatrix()
    {
        DataTable dtt = new DataTable();
        dtt.Columns.Add("CERTIFICADO_NUM");
        dtt.Columns.Add("SUCURSAL_DESTINO");
        dtt.Columns.Add("OFICINA_DESTINO");
        dtt.Columns.Add("FECHA_INGRESO");
        ViewState["dtt"] = dtt;
        return dtt;
    }

    protected void ddlOfiDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal("1", out sError);
            string sCodigo = ddlSucDestino.SelectedValue.ToString();
            txtOfiDestinoCod.Text = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][0].ToString();



            dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, objUse.SCodSuc, "F", out sError);

            ddlAgeDestino.DataTextField = "descripcion";
            ddlAgeDestino.DataValueField = "codigo_agencia";
            ddlAgeDestino.DataSource = dt.Tables[0];
            ddlAgeDestino.DataBind();
            ddlSucDestino_SelectedIndexChanged(null, null);

            txtSucDestinoCod.Text = dt.Tables[0].Rows[0][0].ToString();
            generaCertificados();

        }
        catch
        {
            lblMensaje.Text = "Revise los datos de apertura. " + sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS APERTURA ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + "Tipo: " + " ERROR : DATOS APERTURA";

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
            DataSet dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, objUse.SCodSuc, "F", out sError);
            txtSucDestinoCod.Text = dt.Tables[0].Rows[ddlAgeDestino.SelectedIndex][0].ToString();
            generaCertificados();
        }
        catch
        {
            lblMensaje.Text = "Revise los datos de apertura. " + sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS APERTURA ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : DATOS APERTURA";

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }



    private void generaCertificados()
    {
        if (IsPostBack)
        {
            int i = Convert.ToInt32(txtRInicial.Text);
            int f = Convert.ToInt32(txtRFinal.Text);

            if (i <= f)
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
                string s1 = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][0].ToString();
                string s2 = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][1].ToString();
                dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, objUse.SCodSuc, "F", out sError);
                string s3 = dt.Tables[0].Rows[ddlAgeDestino.SelectedIndex][0].ToString();
                string s4 = dt.Tables[0].Rows[ddlAgeDestino.SelectedIndex][1].ToString();

                dtt = (DataTable)ViewState["dtt"];
                dtt = generatrix();

                try
                {
                    dtt.Rows.Clear();
                }
                catch { }
                for (int j = i; j < f + 1; j++)
                {
                    DataRow fila = dtt.NewRow();
                    fila["CERTIFICADO_NUM"] = j.ToString();
                    fila["SUCURSAL_DESTINO"] = s1 + " - " + s2;
                    fila["OFICINA_DESTINO"] = s3 + " - " + s4;
                    fila["FECHA_INGRESO"] = System.DateTime.Now.ToString();

                    dtt.Rows.Add(fila);
                }
                dtt.AcceptChanges();
                grdCertificados.DataSource = dtt;
                grdCertificados.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("Error al seleccionar Rangos");
                txtRInicial.Text = "1";
                txtRFinal.Text = "2";
                grdCertificados.DataSource = null;
                grdCertificados.DataBind();
            }
            cmdImprimir.Attributes.Remove("style");
        }
    }

    protected void cmdGuardar_Click(object sender, EventArgs e)
    {//GUARDA Y CIERRA CERTIFICADOS DE DEPÓSITO
        string sPVError = "";
        string sError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT S_GENERA_CERTIFICADOS.NEXTVAL FROM dual", out sError));
            string seq = Convert.ToString(ds.Tables[0].Rows[0][0]);
            dtt = (DataTable)ViewState["dtt"];
            if ((new clsTransaccion(objGen)).grabaCertificadosDeposito(objUse.SCodigoEmp, seq, txtRInicial.Text, txtRFinal.Text, objUse.SCodSuc, objUse.SCodAge,
                ddlSucDestino.Text, ddlAgeDestino.Text, objUse.SCodigoUser, System.DateTime.Now.ToString(), dtt, out sPVError, out sError))
            {
                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se han guardado correctamente los certificados de depósito con el número de secuencia: " + seq.ToString());
                    txtRInicial.Text = "1";
                    txtRFinal.Text = "2";
                    grdCertificados.DataSource = null;
                    grdCertificados.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : SECUENCIA CERTIFICADOS " + sPVError, sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  SECUENCIA CERTIFICADOS " + sPVError);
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SECUENCIA CERTIFICADOS " + sPVError, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  SECUENCIA CERTIFICADOS " + sPVError);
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
           // OKMessageBox1.ShowMessage("Debe generar certificados en la secuencia correcta antes de grabar." + sPVError, "Error");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : SECUENCIA CERTIFICADOS "+sPVError, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SECUENCIA CERTIFICADOS "+sPVError);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdImprimir_Click(object sender, EventArgs e)
    {

    }

    protected void cmdBuscar_Click(object sender, EventArgs e)
    {//genera certificados -- prototipo
        generaCertificados();

        dsCertficados ds = new dsCertficados();

        DataTable dt = ds.Tables[0];


        dt.Rows.Clear();
        for (int i = 0; i < grdCertificados.Rows.Count; i++)
        {
            DataRow fila = dt.NewRow();
            fila["num_Certificado"] = grdCertificados.Rows[i].Cells[0].Text;
            fila["Sucursal_Destino"] = grdCertificados.Rows[i].Cells[1].Text;
            fila["Oficina_Destino"] = grdCertificados.Rows[i].Cells[2].Text;
            fila["Fecha_Ingreso"] = System.DateTime.Now.ToString();

            dt.Rows.Add(fila);
        }
    }
    protected void btcancela_Click(object sender, EventArgs e)
    {

    }
}