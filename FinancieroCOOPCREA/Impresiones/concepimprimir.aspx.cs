using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Impresiones_concepimprimir : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
        lblNombreRazonSocial.Text =  datos["item11"];
        lblCedulaRuc.Text = datos["item12"];
        lblActEco.Text = datos["item13"];
        lblRepLegal.Text =  datos["item14"];
        lblciudad.Text = datos["item15"];
        lbldireccion.Text = datos["item16"];
        lblTelefonos.Text = datos["item17"];
        lblRazonSocial2.Text = datos["item21"];
        lblCedulaRuc2.Text = datos["item22"];
        lblActEco2.Text = datos["item23"];
        lblRepresentante2.Text = datos["item24"];
        lblciudad2.Text = datos["item25"];
        lbldireccion2.Text = datos["item26"];
        lbltelefonos2.Text = datos["item27"];
        lblmonto.Text = datos["item31"];
        lbltipo.Text = datos["item32"];
        lblNroCuenta.Text = datos["item33"];

        lblTipoCuenta.Text = datos["item34"];
        lblOtros.Text = datos["item35"];
        lblProviene.Text = datos["item36"];
        lblSeraUtilizado.Text = datos["item37"];

    }
}