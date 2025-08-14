<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListadoSocioPopupIngre.aspx.cs" Inherits="ListadoSocio" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">


.modalPopup {
	    border: 3px solid Gray;
            background-color:#ffffdd;
	        padding:3px;
	}
.modalPopup {
	background-color:#ffffdd;
	border-width:3px;
	border-style:solid;
	border-color:Gray;
	padding:3px;
	width:250px;
}
.modalPopup p {
    padding: 5px;
}
.modalPopup p {
    padding: 5px;
}
p
{
    margin-bottom: 10px;
    line-height: 1.6em;
}
        .popup_Container {
	        background-color:#99A9B3;
	        border:2px solid #000000;
	        padding: 0px 0px 0px 0px;
        }        
        .popup_Titlebar {
	        background: url(../Images/titlebar_bg.jpg);
	        height: 29px;
        }
        .ModalPopupBG
        {
	        background-color: #666699;
	        filter: alpha(opacity=50);
	        opacity: 0.7;
        }
        .TitlebarLeft 
        {
	        float:left;
	        padding-left:5px;
	        padding-top:5px;
	        font-family:Arial, Helvetica, sans-serif;
	        font-weight:bold;
	        font-size:12px;
	        color:#FFFFFF;
        }
        .TitlebarRight 
        {
	        background:url(../Images/cross_icon_normal.png);
	        background-position:right;
	        background-repeat:no-repeat;
	        height:15px;
	        width:16px;
	        float:right;
	        cursor:pointer;
	        margin-right:5px;
	        margin-top:5px;
        }    
    </style>   

    <script language="javascript" type="text/javascript">
            function mostrarMensaje(me) {
                window.parent.document.getElementById('Hiddeni').value = me;
                window.parent.document.getElementById('btnOkayi').click();
            }
            function cancel() {
                window.parent.document.getElementById('btnCanceli').click();
            }
    </script>

</head>
<body style="height: 319px">
    <form id="form1" runat="server">
        <div style="height: 315px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Buscar Socio por Nombre
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                        </div>
                    </div>

                    <table>
                        <tr>

                           <td>
                                <asp:RadioButton ID="rnom" runat="server" Text="por Nombre   " Checked="True" 
                                    GroupName="ban" />
                                <br />
                                <asp:RadioButton ID="rced" runat="server" Text="por Código   " 
                                 GroupName="ban" />
                            </td>

                            <td>
                               Tipo:
                                <asp:DropDownList ID="ddlTipo" runat="server">
                                    <asp:ListItem Value="1">Natural</asp:ListItem>
                                    <asp:ListItem Value="2">Juridica</asp:ListItem>
                                    <asp:ListItem Value="3">Informal</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            
                            <td>
                                 <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>                          
                            </td>
                            
                            <td>
                                <asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Encontrar" />                            
                            </td>

                            <td>
                                <asp:Label ID="lblmensa" runat="server" Text=""></asp:Label>
                            </td>
                                                   
                        </tr>                    
                    </table>



                    
                    
                    <asp:MultiView ID="MultiView1" runat="server">
                        <asp:View ID="View1" runat="server">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
                                onrowcommand="GridView1_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Socio">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true" 
                                                Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                                    
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </asp:View>
                        <asp:View ID="View2" runat="server">
                            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False"
                                onrowcommand="GridView2_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cuenta">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumCuenta0" runat="server" Height="25px" ReadOnly="true" 
                                                Text='<%# Eval("cuen_numero_cuenta") %>' Width="87px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                    <asp:BoundField DataField="codigo_socio" HeaderText="Codigo Socio" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>

                        </asp:View>

                          <asp:View ID="View3" runat="server">
                            <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" 
                                    OnRowCommand="GridView3_RowCommand">                                
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Socio">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumCuenta1" runat="server" Height="25px" ReadOnly="true" 
                                                Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                    <asp:BoundField DataField="mcli_numero_id" HeaderText="Num. ID" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </asp:View>



                    </asp:MultiView>
                </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
