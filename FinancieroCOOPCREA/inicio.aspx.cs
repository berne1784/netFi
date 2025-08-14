using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class inicio : System.Web.UI.Page
{
    public string SilverlightInitParams { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        //string parametro = Request.QueryString["p"];

        //String IP = "201.238.171.182";//HttpContext.Current.Request.ServerVariables["SERVER_NAME"];
        //String PORT = HttpContext.Current.Request.ServerVariables["SERVER_PORT"];
        ////if (IP.Equals("127.0.0.1"))
        ////    IP = "localhost";
        //SilverlightInitParams = string.Format("ip={0},port={1}", IP, PORT);
    }
}