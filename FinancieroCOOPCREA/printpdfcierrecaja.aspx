<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfcierrecaja.aspx.cs" Inherits="printpdfaperturacaja" UICulture="es" Culture="es-MX" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <table style="width:100%;">

            <tr>
                <td style="text-align: center; font-size: x-large; font-weight: bold" colspan="2">
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:Label ID="Label4" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:Label ID="Label5" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:Label ID="Label6" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:Label ID="Label7" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

            <tr>
                <td></td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:Label ID="Label8" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
                        Width="100%">
                        <Columns>
                            <asp:BoundField DataField=" " HeaderText=" " />
                            <asp:BoundField DataField="Efectivo" HeaderText="Efectivo" />
                            <asp:BoundField DataField="Cheque" HeaderText="Cheque" />
                            <asp:BoundField DataField="Total" HeaderText="Total" />
                        </Columns>
                     
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:Label ID="Label9" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" 
                        Width="100%" ShowHeader="False">
                        <Columns>
                            <asp:BoundField DataField=" " HeaderText=" " />
                            <asp:BoundField DataField="Efectivo" HeaderText="Efectivo" />
                            <asp:BoundField DataField="Cheque" HeaderText="Cheque" />
                            <asp:BoundField DataField="Total" HeaderText="Total" />
                        </Columns>
                     
                    </asp:GridView>
                </td>
            </tr>


             <tr>
                <td style="text-align: center">
                   ..............................
                </td>

                 <td style="text-align: center">
                   ..............................
                </td>
            </tr>

            <tr>
                <td style="text-align: center">
                   Elaborado
                   
                </td>

                 <td style="text-align: center">
                   Revisado
                </td>
            </tr>
            

             <tr>
                <td colspan="2">
                    <asp:Label ID="Label12" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:Label ID="Label13" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" 
                        Width="100%" ShowHeader="False">
                        <Columns>                            
                            <asp:BoundField DataField="Denominacion" HeaderText="Denominacion" />
                            <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                            <asp:BoundField DataField="Valor" HeaderText="Valor" />
                        </Columns>
                     
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:Label ID="Label14" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr>
                <td colspan="2">
                    <asp:GridView ID="GridView4" runat="server" AutoGenerateColumns="False" 
                        Width="100%" ShowHeader="False">
                        <Columns>
                            <asp:BoundField DataField=" " HeaderText=" " />
                            <asp:BoundField DataField="Efectivo" HeaderText="Efectivo" />
                            <asp:BoundField DataField="Cheque" HeaderText="Cheque" />
                            <asp:BoundField DataField="Total" HeaderText="Total" />
                        </Columns>
                     
                    </asp:GridView>
                </td>
            </tr>


             <tr>
                <td style="text-align: center">
                   ..............................
                </td>

                 <td style="text-align: center">
                   ..............................
                </td>
            </tr>

            <tr>
                <td style="text-align: center">
                   Elaborado
                   
                </td>

                 <td style="text-align: center">
                   Revisado
                </td>
            </tr>






            <tr>
                <td>
                    <asp:GridView ID="grdCuerpo" runat="server" GridLines="None" 
                        AutoGenerateColumns="false" Width="100%">
                        <Columns>
                             <asp:BoundField DataField="LINEA" HeaderText="______________________" />
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    <div style="text-align: right">
    
        <asp:Label ID="lblMensa" runat="server"></asp:Label>
    
    </div>
    </form>
</body>
</html>
