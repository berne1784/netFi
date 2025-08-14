using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosMantenimiento;

public partial class Mantenimiento_MantUsuariosConsultaWeb : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TipoUsuariosWeb(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            rblEsSocio_SelectedIndexChanged(null, null);
        }
    }

    private void TipoUsuariosWeb(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsPWUsuarios((objGeneral)Session["servidor"])).DatosTipoUsuario(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlTiposUsuario.DataValueField = "tip_usu_codigo";
                    ddlTiposUsuario.DataTextField = "tip_usu_descripcion";

                    ddlTiposUsuario.DataSource = ds.Tables[0];
                    ddlTiposUsuario.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : TIPO USUARIO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TIPO USUARIO";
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

            sEtiqueta = "Exception : TIPO USUARIO";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información del socio." + " < br > " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void rblEsSocio_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblEtiquetaSocio.Visible = false;
        txtCodigoSocio.Visible = false;
        btnBuscaSocio.Visible = false;

        txtIdentificacion.Text = "";
        txtNombres.Text = "";
        txtApellidos.Text = "";
        txtCelular.Text = "";
        txtEmail.Text = "";
        txtDireccion.Text = "";
        txtUsuarioWeb.Text = "";
        txtContrasena.Text = "";

        ddlTiposUsuario.SelectedIndex = 0;

        if (rblEsSocio.SelectedValue=="S")
        {
            lblEtiquetaSocio.Visible = true;
            txtCodigoSocio.Visible = true;
            btnBuscaSocio.Visible = true;
        }
    }

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscaDatosSocio_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            DataSet ds = (new clsPWUsuarios ((objGeneral)Session["servidor"])).DatosSocio(txtCodigoSocio.Text,out sPV_Error, out sError);
            if(sError.Length==0)
            {
                if(sPV_Error.Length==0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        txtIdentificacion.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                        txtNombres.Text = ds.Tables[0].Rows[0]["nombres"].ToString();
                        txtApellidos.Text = ds.Tables[0].Rows[0]["apellidos"].ToString();
                        txtCelular.Text = ds.Tables[0].Rows[0]["celular"].ToString();
                        txtEmail.Text = ds.Tables[0].Rows[0]["email"].ToString();
                        txtDireccion.Text = ds.Tables[0].Rows[0]["direccion"].ToString();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No existe información con el código ingresado.");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : DATOS SOCIO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS SOCIO");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar la información del socio." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : DATOS SOCIO");
        }
    }
}