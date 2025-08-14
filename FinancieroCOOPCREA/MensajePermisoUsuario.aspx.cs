using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MensajePermisoUsuario : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox1.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb1_OkButtonPressed);

        if (!IsPostBack)
        {
            OKMessageBox1.ShowMessage("<h1>ESTIMADO USURIO UD. NO TIENE PERMISOS PARA ESTA OPCIÓN<h1>");
        }
    }

    void omb1_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("Default2.aspx");
    }
}