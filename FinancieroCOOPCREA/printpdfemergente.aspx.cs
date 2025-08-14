using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class printpdfemergente : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        frameImprRete.Attributes["src"]="printpdf.aspx?pagina=" + Request["pagina"] + "&hoja=" + Request["hoja"] + "&parametros=" + Request["parametros"];
    }
}