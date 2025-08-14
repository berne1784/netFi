using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using System.Data;
using CapaDeDatosCaja;
using CapaDeValidacion;

public partial class Credito_CastigoCartera : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D8_FRMCASTIGO_CARTERA";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }


    private void CargaDatos()
    {
        //tdatos.Visible = false;
        //tcalcula.Visible = false;
        lblNumCred.Text = null;
        try
        {
            if (txtNumeroCuenta.Text.Trim().Length == 0)
            {
                txtNumeroCuenta.Text = "";
                txtCliente.Text = "Cuenta inválida";

                return;
            }

            string sDevuelveCancelados;

            if (Chkcancelados.Checked)
                sDevuelveCancelados = "S";
            else
                sDevuelveCancelados = "N";

            string sNoCuenta = txtNumeroCuenta.Text;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select MCLI_NUMERO_ID, CODIGO_SOCIO, MCLI_APELLIDO_MAT, MCLI_APELLIDO_PAT, MCLI_NOMBRES from socios WHERE CODIGO_SOCIO=" + sNoCuenta, out sError));
            //txtCliente.Text = dt1.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString().Trim();
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select vds.mcli_numero_id, vds.codigo_socio, vds.nombres_socio from v_datos_socios vds where codigo_socio = " + sNoCuenta, out sError));
            txtCliente.Text = dt1.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();

            string sMensajeria1 = "", sPv_Error;
            try
            {

                DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", sNoCuenta, sDevuelveCancelados, out sMensajeria1, out sPv_Error, out sError);

                if (sMensajeria1.Trim().Length > 0 && sMensajeria1.Trim() != "null")
                    OKMessageBox1.ShowMessage(sMensajeria1);
                if (sPv_Error.Trim().Length > 0 && sPv_Error.Trim() != "null")
                {
                    OKMessageBox1.ShowMessage(sPv_Error);
                    //limpia();
                    return;
                }

                grdCreditos.DataSource = dt2.Tables[0];
                grdCreditos.DataBind();
            }
            catch
            {
                if (sMensajeria1.Trim().Length > 0 && sMensajeria1.Trim() != "null")
                {
                    OKMessageBox1.ShowMessage("No hay créditos registrados para esta cuenta...<br/>" + sMensajeria1);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No hay créditos registrados para esta cuenta...");
                }
                //limpia();
            }

        }
        catch
        {
            txtNumeroCuenta.Text = "";
            if (sError.Trim().Length == 0)
                txtCliente.Text = "Cuenta no válida";
            else
                txtCliente.Text = sError;
        }


    }

    void GuardarDatos()
    {
        try
        {
            string sPV_Error, sError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            bool b = (new clsCaja(objGen)).GuardarCastigos(objUse.SCodigoEmp, lblNumCred.Text, txtNumeroCuenta.Text, objUse.SCodigoUser, out sPV_Error, out sError);
            if (b && sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El Castigo se ha realizado exitosamente...");
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCliente_TextChanged(object sender, EventArgs e)
    {
        CargaDatos();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        CargaDatos();
    }

    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sNoCuenta = txtNumeroCuenta.Text;
        // string sDevuelveCancelados;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        lblNumCuentaPC.Text = null;

        if (e.CommandName == "selecc")
        {
            for (int i = 0; i < grdCreditos.Rows.Count; i++)
                grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            //Label1.Text = grdCreditos.Rows[rowNum].Cells[3].Text;
            lblNumCred.Text = grdCreditos.Rows[rowNum].Cells[6].Text;
            //Label3.Text = grdCreditos.Rows[rowNum].Cells[7].Text;
            //lblFechaCon.Text = grdCreditos.Rows[rowNum].Cells[8].Text;

            lblNumCuentaPC.Text = grdCreditos.Rows[rowNum].Cells[9].Text;

            //oculto2.Text = rowNum.ToString();
            //WebControl style = new WebControl(HtmlTextWriterTag);
            grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            //cargaRestos(rowNum);

            //int rowNum = int.Parse(e.CommandArgument.ToString());
            //oculto2.Text = rowNum.ToString();
            //cargaRestos(rowNum);

            /*///////////////////////////////////////////////////////////////////////////////////////////////////
             ////////////////////////////////////////////////////////////////////////////////////////////////////
             /////////////////////////CODIGO AGREGADO PERMITE CARGAR LA TASA DE INTERES//////////////////////////
             ////////////////////////////////////////////////////////////////////////////////////////////////////*/
            string sDevuelveCancelados;
            //string sDevuelveCancelados;

            if (Chkcancelados.Checked)
                sDevuelveCancelados = "S";
            else
                sDevuelveCancelados = "N";
            string sMensajeria, sPv_Error;
            DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", sNoCuenta, sDevuelveCancelados, out sMensajeria, out sPv_Error, out sError);
            grdCreditos.DataSource = dt2.Tables[0];
            //grdCreditos.DataBind();

            //txtTasaInteres.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)][14].ToString();
            /*///////////////////////////////////////////////////////////////////////////////////////////////////
 ////////////////////////////////////////////////////////////////////////////////////////////////////*/
        }

    }
    protected void Chkcancelados_CheckedChanged(object sender, EventArgs e)
    {

    }
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtNumeroCuenta.Text.Length != 0)
        {
            if (lblNumCred.Text.Length != 0)
            {
                GuardarDatos();
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Credito...");

            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...");
        }
    }

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }
}