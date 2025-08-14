using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class prueba : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        string url = "http://192.168.1.12:8084/WebReport/prueba?parametros={autor=" + TextBox1.Text + ",titulo=" + TextBox2.Text + "}";
        Iframe2.Attributes["src"] = url;
    }
}