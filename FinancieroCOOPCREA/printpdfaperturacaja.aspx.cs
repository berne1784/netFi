using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;

public partial class printpdfaperturacaja : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "printpdfaperturacaja";
    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
        Dictionary<String, String> servidor = (new clsComun()).convertToMap(Request["servidor"]);
        Dictionary<String, String> usuario = (new clsComun()).convertToMap(Request["usuario"]);

        //DataSet dtDatos = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).
        //                    sacarEmpresaSusursalAgenciaUsuarioPeriodo(usuario["periodo"], usuario["empresa"], usuario["sucursal"],
        //                                                                usuario["agencia"], usuario["usuario"], out sError);

        DataSet dt = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).CargarImpresionApertura(usuario["empresa"],
                                                                   datos["moneda"], usuario["sucursal"], usuario["agencia"], usuario["usuario"],
                                                                   datos["numapertura"], datos["fecha"], out sError);

        try
        {
            lblEmpresa.Text = dt.Tables[0].Rows[0]["empresa"].ToString();
            lblOficina.Text = dt.Tables[0].Rows[0]["agencia"].ToString();
            lblNumApertura.Text = dt.Tables[0].Rows[0]["codigo_apertura"].ToString();
            lblFechaApertura.Text = dt.Tables[0].Rows[0]["fecha_apertura"].ToString();
            lblFechaImpr.Text = dt.Tables[0].Rows[0]["fecha_impresion"].ToString();
            lblMoneda.Text = dt.Tables[0].Rows[0]["moneda"].ToString();
            lblSecuencia.Text = dt.Tables[0].Rows[0]["secuencia"].ToString();

            lblTotalDesglose.Text = datos["totalefectivo"];
            lblTotalMoneda.Text = datos["totalefectivo"];
            lblTotalChequeDesglose.Text = datos["totalecheque"];

            lblCajero.Text = dt.Tables[0].Rows[0]["usuario"].ToString();

            grdEfectivo.DataSource = dt.Tables[1];
            grdEfectivo.DataBind();

            grdCheque.DataSource = dt.Tables[2];
            grdCheque.DataBind();

        }
        catch
        {
           // lblEmpresa.Text = datos["fecha"] + sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR IMPRESIONES APERTURA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblEmpresa.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : CARGAR IMPRESIONES APERTURA "+ datos["fecha"] + sError;

                return;
            }
            else
            {

                lblEmpresa.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }

        }
    }
}