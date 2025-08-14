<%@ Page Language="C#" AutoEventWireup="true" CodeFile="prueba.aspx.cs" Inherits="prueba" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" type="text/javascript">

        function printContent(div_id) {
            var DocumentContainer = document.getElementById(div_id);
            var html = '<html><head>' +
               // '<link href="css/template.css" rel="stylesheet" type="text/css" />' +
                '</head><body' +
                DocumentContainer.innerHTML +
                '</body></html>';
            var WindowObject = window.open("", "PrintWindow", "width=400,height=360,top=50,left=50,toolbars=no,scrollbars=yes,status=no,resizable=yes");
            WindowObject.document.writeln(html);
            WindowObject.document.close();
            WindowObject.focus();
            WindowObject.print();
            WindowObject.close();
//            document.getElementById('print_link').style.display = 'block';
        }

      </script>
    
    </head>
<body style="font-family:Tahoma; font-size:small">
    <form id="form1" runat="server">
    <div>

              
                    <table style="width:100%;">
                                    <tr>
                                        <td >
                                            codigo</td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td >
                                            nombre</td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td >
                                            apellido</td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                </table>
                    <table style="width:100%;">
                        <tr>
                            <td>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                            </td>
                            <td>
                                
                            </td>
                        </tr>
                        <tr>
                            <td>
                   <asp:Button ID="Button2" runat="server" onclick="Button2_Click" Text="Button" />
        
    
                            </td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <iframe id="Iframe2" runat="server" frameborder="0"
                         height="400px" width="700px" scrolling="auto">
                    </iframe>
                    </td>
                        </tr>
                    </table>
        
    
    </div>
    </form>
    
</body>
</html>
