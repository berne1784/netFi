using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

public partial class UserControls_SINOMessageBoxPopup : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSI.OnClientClick = String.Format("fnClickSINO('{0}','{1}')", btnSI.UniqueID, "");
        btnNO.OnClientClick = String.Format("fnClickSINO('{0}','{1}')", btnNO.UniqueID, "");
    }

    public void ShowMessage(string Message)
    {
        lblMessage.Text = Message;
        lblCaption.Text = "";
        tdCaption.Visible = false;
        mpext.Show();
    }

    public void ShowMessage(string Message, string Caption)
    {
        lblMessage.Text = Message;
        lblCaption.Text = Caption;
        tdCaption.Visible = true;
        mpext.Show();
    }

    public void Hide()
    {
        lblMessage.Text = "";
        lblCaption.Text = "";
        mpext.Hide();        
    }

    public void btnSI_Click(object sender, EventArgs e)
    {
        OnSIButtonPressed(e);
    }

    public delegate void SIButtonPressedHandler(object sender, EventArgs args);
    public event SIButtonPressedHandler SIButtonPressed;
    protected virtual void OnSIButtonPressed(EventArgs e)
    {
        if (SIButtonPressed != null)
            SIButtonPressed(btnSI, e);
    }

    public void btnNO_Click(object sender, EventArgs e)
    {
        OnNOButtonPressed(e);
    }

    public delegate void NOButtonPressedHandler(object sender, EventArgs args);
    public event NOButtonPressedHandler NOButtonPressed;
    protected virtual void OnNOButtonPressed(EventArgs e)
    {
        if (NOButtonPressed != null)
            NOButtonPressed(btnNO, e);
    }
}

