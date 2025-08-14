using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCompras;

public partial class Default3 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        modot("n");
    }
    protected void ibBusca_Click(object sender, ImageClickEventArgs e)
    {
        TabContainer1.ActiveTabIndex = 1;
    }

    private void modot(string m)
    {
        if (m.Equals("n"))
        {
            ibNuevo.Visible = true;
            ibGuarda.Visible = true;
            ibBorra.Visible = false;
            ibDeshace.Visible = false;
            ibImprime.Visible = false;
            ibBusca.Visible = true;
        }
        else

        if (m.Equals("e"))
        {
            ibNuevo.Visible = true;
            ibGuarda.Visible = true;
            ibBorra.Visible = true;
            ibDeshace.Visible = true;
            ibImprime.Visible = true;
            ibBusca.Visible = true;
        }
    }
    protected void cmdBusca_Click(object sender, EventArgs e)
    {
        modot("e");
    }
}