using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FormasErrores_Error403 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnSalir_Click(object sender, EventArgs e)
    {
        Session["servidor"] = null;
        Session["usuarios"] = null;
        Response.Redirect("~/default2.aspx");
    }
}