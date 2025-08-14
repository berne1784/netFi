using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDatosFacturacion;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Collections.Specialized;
using Neodynamic.SDK.Web;
using CapaDeValidacion;

public partial class FacturacionClientes : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "V_ELAB_FACT_CLI";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (!IsPostBack)
        {
            txtRucCedPas.Enabled = false;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (rdSocioNo.Checked)
            {
                rdSocioNo.Checked = true;
            }
            else
            {
                rdSocioSi.Checked = false;
            }

            ddlTipoIdentificacion_TextChanged(null, null);
        }



    }
    protected void rdSocioSi_CheckedChanged(object sender, EventArgs e)
    {

        rdSocioNo.Checked = false;
        lblCodSocio.Visible = true;
        txtCodSocio.Visible = true;
        btnBusquedaSocio.Visible = true;

    }
    protected void rdSocioNo_CheckedChanged(object sender, EventArgs e)
    {
        rdSocioSi.Checked = false;
        lblCodSocio.Visible = false;
        txtCodSocio.Visible = false;
        btnBusquedaSocio.Visible = false;

    }

    protected void txtCodSocio_TextChanged(object sender, EventArgs e)
    {
        BtnBuscaSocio_Click(null, null);
    }
    protected void BtnBuscaSocio_Click(object sender, EventArgs e)
    {
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtCodSocio.Text);
        txtCodSocio.Text = L[0].ToString();
        try
        {
            txtTipoSocio.Text = L[1].ToString();
        }
        catch { }

        recuperaSocio();
    }

    private void recuperaSocio()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dti;

        string sError = "";

        //DataSet ds2 = ((new clsInformacion(objGen)).CargarDatosSql("select sing_tipopersona from socios WHERE codigo_socio =" + txtCodSocio.Text, out sError));
        DataSet ds2 = ((new clsInformacion(objGen)).CargarDatosSql("select sing_tipopersona from v_datos_socios where codigo_socio = " + txtCodSocio.Text, out sError));
        string sTipoPersona = ds2.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();

        if (txtTipoSocio.Text.Trim().Equals("1") || sTipoPersona.ToString().Equals("1"))//natural
        {

            dti = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodSocio.Text, "1", out sError);
            if (dti.Tables[0].Rows.Count > 0)
            {
                txtNombre.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + ' ' + dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + ' ' + dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString();
                txtRepresentante.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + ' ' + dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + ' ' + dti.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString();

                //DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_identificacion, mcli_numero_id, email from socios WHERE codigo_socio =" + txtCodSocio.Text, out sError));
                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_identificacion, mcli_numero_id, email from v_datos_socios where codigo_socio =" + txtCodSocio.Text, out sError));
                if (ds.Tables[0].Rows[0]["codigo_identificacion"].ToString().Equals("C"))
                {
                    ddlTipoIdentificacion.SelectedValue = "05";
                }

                txtCedulaRuc.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();

                string sSexo = dti.Tables[0].Rows[0]["SING_SEXO"].ToString();
                if (sSexo.ToString().Equals("M"))
                {
                    chkMasculino.Checked = true;
                }
                else
                {
                    chkFemenino.Checked = true;
                }

                //DataSet ds1 = ((new clsInformacion(objGen)).CargarDatosSql("select mcli_calle_prin, mcli_calle_secu, mcli_numerocasa, mcli_telefonos from socios_direcciones WHERE codigo_socio =" + txtCodSocio.Text + " and fecha_ingreso=(select max(fecha_ingreso) from socios_direcciones where codigo_socio=" +txtCodSocio.Text + ") ", out sError));
                DataSet ds1 = ((new clsInformacion(objGen)).CargarDatosSql("select vds.mcli_calle_prin, vds.mcli_calle_secu, vds.mcli_numerocasa, vds.mcli_telef_dir as mcli_telefonos from v_datos_socios vds where codigo_socio = " + txtCodSocio.Text, out sError));
                txtDireccion.Text = ds1.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + ' ' + ds1.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + ' ' + ds1.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                txtTelefono.Text = ds1.Tables[0].Rows[0]["mcli_telefonos"].ToString();
                txtEmail.Text     = ds.Tables[0].Rows[0]["email"].ToString();
            }
            }
        else
        {
            if (txtTipoSocio.Text.Trim().Equals("2") || sTipoPersona.ToString().Equals("2"))//juridica
            {
                DataSet dtij = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtCodSocio.Text, out sError);

                txtNombre.Text = dtij.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString();
                txtRepresentante.Text = dtij.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + ' ' + dtij.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString();

                //DataSet dsj = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_identificacion, mcli_numero_id, email from socios WHERE codigo_socio =" + txtCodSocio.Text, out sError));
                DataSet dsj = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_identificacion, mcli_numero_id, email from v_datos_socios where codigo_socio =" + txtCodSocio.Text, out sError));
                if (dsj.Tables[0].Rows[0]["codigo_identificacion"].ToString().Equals("R"))
                {
                    ddlTipoIdentificacion.SelectedValue = "04";
                }

                //ddlTipoIdentificacion.SelectedValue = dsj.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                txtCedulaRuc.Text = dsj.Tables[0].Rows[0]["mcli_numero_id"].ToString();

                chkMasculino.Enabled = false;
                chkFemenino.Enabled = false;

                //DataSet ds1j = ((new clsInformacion(objGen)).CargarDatosSql("select mcli_calle_prin, mcli_calle_secu, mcli_numerocasa, mcli_telefonos from socios_direcciones WHERE codigo_socio =" + txtCodSocio.Text + " and fecha_ingreso=(select max(fecha_ingreso) from socios_direcciones where codigo_socio=" + txtCodSocio.Text + ") ", out sError));
                DataSet ds1j = ((new clsInformacion(objGen)).CargarDatosSql("select vds.mcli_calle_prin, vds.mcli_calle_secu, vds.mcli_numerocasa, vds.mcli_telef_dir as mcli_telefonos from v_datos_socios vds where codigo_socio = " + txtCodSocio.Text, out sError));
                txtDireccion.Text = ds1j.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + ' ' + ds1j.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + ' ' + ds1j.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                txtTelefono.Text = ds1j.Tables[0].Rows[0]["mcli_telefonos"].ToString();
                txtEmail.Text = dsj.Tables[0].Rows[0]["email"].ToString();

            }


        }
    }
   
    private void guardar()
    {
        try
        {
            string sMensaje, pv_CodCliente;

            if (rdSocioNo.Checked && txtCodCliente.Text.Length == 0)
            {
                txtCodSocio.Text = "0";
                txtCodCliente.Text = "0";
            }

            if (rdSocioSi.Checked && txtCodCliente.Text.Length == 0)
            {
                txtCodCliente.Text = "0";
            }

            if (ddlTipoIdentificacion.SelectedValue.ToString().Equals("05") && txtCedulaRuc.Text.Length != 10)
            {
                OKMessageBox1.ShowMessage(txtCedulaRuc.Text + " El campo cédula debe ser de 10 caracteres.");
                return;
            }
            else
            {
                if (ddlTipoIdentificacion.SelectedValue.ToString().Equals("04") && txtCedulaRuc.Text.Length != 13)
                {
                    OKMessageBox1.ShowMessage(txtRucCedPas.Text + " Si ingresa Ruc debe ser igual a 13 caracteres.");
                    return;
                }
            }


            if (txtEmail.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage(txtEmail.Text + " El correo electronico es obligatorio.");
                return;
            }


            if ((new clsFacturacion((objGeneral)Session["servidor"])).p_ingreso_fact_socio(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodCliente.Text, txtCodSocio.Text, txtCedulaRuc.Text, ddlTipoIdentificacion.SelectedValue,
                                                                                            txtNombre.Text, txtRepresentante.Text, chkMasculino.Checked ? "M" : "F", txtTelefono.Text, txtDireccion.Text,
                                                                                           txtEmail.Text, rdSocioSi.Checked ? "S" : "N", chkRelaEmp.Checked ? "1" : "0", chkEmpPublica.Checked ? "1" : "0", lblAccion.Text,
                                                                                           out sMensaje, out sError, out pv_CodCliente))
            {


                if (sError.Trim().Length == 0)
                {
                    txtCodCliente.Text = pv_CodCliente;
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INGRESO FACTURA SOCIO", sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INGRESO FACTURA SOCIO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void CargaDatosClientes()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        DataSet dti = (new clsFacturacion(objGen)).p_obtiene_clientes(objUse.SCodigoEmp, txtNomBus.Text,"0", out sError);
        grdFactClientes.DataSource = dti.Tables[0];
        grdFactClientes.DataBind();

    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {

        CargaDatosClientes();
    }
    protected void grdFactClientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "seleccionar")
            {
                chkFemenino.Checked = false;
                chkMasculino.Checked = false;

                //if (e.CommandName == "salir")
                //{
                //    int rowNum = int.Parse(e.CommandArgument.ToString());
                //    string sCodigoBanco = ((Label)grdBancos.Rows[rowNum].FindControl("lblCodigo")).Text;
                //    DataSet dt = (new clsBancos((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                //                                                                             ((objUsario)Session["usuarios"]).SCodSuc, "", sCodigoBanco, out sError);
                //    txtCodigo.Text = dt.Tables[0].Rows[0]["BAN_CODIGO"].ToString();
                //    txtDescripcion.Text = dt.Tables[0].Rows[0]["BAN_DESCRIPCION"].ToString();
                //}

                

                for (int i = 0; i < grdFactClientes.Rows.Count; i++)
                    grdFactClientes.Rows[i].BackColor = System.Drawing.Color.White;
                int rowNum1 = int.Parse(e.CommandArgument.ToString());
                //WebControl style = new WebControl(HtmlTextWriterTag);
                grdFactClientes.Rows[rowNum1].BackColor = System.Drawing.Color.Yellow;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((Label)grdFactClientes.Rows[rowNum].FindControl("lblCodigo")).Text;
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsFacturacion(objGen)).CargaDatosSQL("select * from fact_clientes WHERE codigo_cliente =" + sCodigo, out sError);

                
                string sSexo = dti.Tables[0].Rows[0]["SEXO"].ToString();
                string sEsSocio = dti.Tables[0].Rows[0]["ES_SOCIO"].ToString();
                string sEmpPublica = dti.Tables[0].Rows[0]["RELACION_EMPRESA"].ToString();
                string sEmpRela = dti.Tables[0].Rows[0]["EMPRESA_PUBLICA"].ToString();

                if (sEsSocio.ToString().Equals("S"))
                {
                    rdSocioSi.Checked = true;
                    rdSocioNo.Checked = false;
                }
                else
                {
                    rdSocioSi.Checked = false;
                    rdSocioNo.Checked = true;
                }


                txtCodSocio.Text = dti.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                txtCodCliente.Text = dti.Tables[0].Rows[0]["CODIGO_CLIENTE"].ToString();
                txtNombre.Text = dti.Tables[0].Rows[0]["RAZON_SOCIAL"].ToString();
                ddlTipoIdentificacion.SelectedValue = dti.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString();
                txtRucCedPas.Text = dti.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString();
                txtCedulaRuc.Text = dti.Tables[0].Rows[0]["NUMERO_ID"].ToString();

                if (sSexo.ToString().Equals("M"))
                {
                    chkMasculino.Checked = true;
                }
                else
                {

                    chkFemenino.Checked = true;
                }
                txtRepresentante.Text = dti.Tables[0].Rows[0]["REPRESENTANTE"].ToString();
                txtDireccion.Text = dti.Tables[0].Rows[0]["DIRECCION"].ToString();
                txtTelefono.Text = dti.Tables[0].Rows[0]["TELEFONO"].ToString();
                txtEmail.Text = dti.Tables[0].Rows[0]["EMAIL"].ToString();

                if (sEmpRela.ToString().Equals("1"))
                {
                    chkRelaEmp.Checked = true;
                }
                else
                {
                    chkRelaEmp.Checked = true;
                }

                if (sEmpPublica.ToString().Equals("1"))
                {
                    chkEmpPublica.Checked = true;
                }
                else
                {
                    chkEmpPublica.Checked = true;
                }
                
            }
        }
        catch { }

    }


    protected void ddlTipoIdentificacion_TextChanged(object sender, EventArgs e)
    {
        if (ddlTipoIdentificacion.SelectedValue.Trim().Equals("04"))//para validar ruc
        {
            txtRucCedPas.Text = "R";
        }
        else
            if (ddlTipoIdentificacion.SelectedValue.Trim().Equals("05"))//para validar cedula
            {
                txtRucCedPas.Text = "C";
            }
            else
            {
                txtRucCedPas.Text = "P";
            }
    }
    //protected void ddlTipoIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlTipoIdentificacion.SelectedValue.Trim().Equals("04"))//para validar ruc
    //    {
    //        txtRucCedPas.Text = "R";
    //    }
    //    else
    //        if (ddlTipoIdentificacion.SelectedValue.Trim().Equals("05"))//para validar cedula
    //        {
    //            txtRucCedPas.Text = "C";
    //        }
    //        else
    //        {
    //            txtRucCedPas.Text = "P";
    //        }

    //}

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Facturacion/Clientes.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblAccion.Text = "GRABAR";
        guardar();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        lblAccion.Text = "ELIMINAR";
        guardar();
    }

    protected void chkMasculino_CheckedChanged(object sender, EventArgs e)
    {
        if (chkMasculino.Checked == true)
            chkFemenino.Checked = false;
        else
            chkFemenino.Checked = true;
    }

    protected void chkFemenino_CheckedChanged(object sender, EventArgs e)
    {
        if (chkFemenino.Checked == true)
            chkMasculino.Checked = false;
        else
            chkMasculino.Checked = true;
    }
}