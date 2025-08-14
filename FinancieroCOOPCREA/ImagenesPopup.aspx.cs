using CapaDatosObjetos;
using CapaDeDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeValidacion;

public partial class ImagenesPopup : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI
    const string CODIGO_OPCION = "ImagenesPopup";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensaje, sEtiqueta;

            lblNumIdSocio.Text = Request["sNumIdSocio"].ToString();
            lblNomSocio.Text = Request["sNomSocio"].ToString();

            CargarDatosImagenes(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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

    public void CargarDatosImagenes(out string sMensaje, out string sEtiqueta)
    {
        string sError;

        sMensaje = "";
        sEtiqueta = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsInformacion(objGen)).CargarDatosSql("SELECT * FROM IMAGENES.FOTOS_FIRMAS_SOCIOS WHERE IDENTIFICACION='" + lblNumIdSocio.Text + "'", out sError);
            if (sError.Length == 0)
            {
                imgBtnFoto.ImageUrl = "imagenes.ashx?ID=" + lblNumIdSocio.Text + "&CAMPO=IMAGEN_FOTO";
                imgBtnFirma.ImageUrl = "imagenes.ashx?ID=" + lblNumIdSocio.Text + "&CAMPO=IMAGEN_FIRMA";
                imgBtnCedula.ImageUrl = "imagenes.ashx?ID=" + lblNumIdSocio.Text + "&CAMPO=IMAGEN_CEDULA";

                imgBtnFoto_Click(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS IMAGENES";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CARGAR DATOS IMAGENES";
            sMensaje = "" + ex;
        }
    }

    protected void imgBtnFoto_Click(object sender, ImageClickEventArgs e)
    {
        imgFotosSocio.ImageUrl = "imagenes.ashx?ID=" + lblNumIdSocio.Text + "&CAMPO=IMAGEN_FOTO";
    }

    protected void imgBtnFirma_Click(object sender, ImageClickEventArgs e)
    {
        imgFotosSocio.ImageUrl = "imagenes.ashx?ID=" + lblNumIdSocio.Text + "&CAMPO=IMAGEN_FIRMA";
    }

    protected void imgBtnCedula_Click(object sender, ImageClickEventArgs e)
    {
        imgFotosSocio.ImageUrl = "imagenes.ashx?ID=" + lblNumIdSocio.Text + "&CAMPO=IMAGEN_CEDULA";
    }
}