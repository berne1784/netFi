<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListadoRubrosPopup.aspx.cs" Inherits="ListadoLugaresPopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .modalPopup {
            border: 3px solid Gray;
            background-color: #ffffdd;
            padding: 3px;
        }

        .modalPopup {
            background-color: #ffffdd;
            border-width: 3px;
            border-style: solid;
            border-color: Gray;
            padding: 3px;
            width: 250px;
        }

            .modalPopup p {
                padding: 5px;
            }

            .modalPopup p {
                padding: 5px;
            }

        p {
            margin-bottom: 10px;
            line-height: 1.6em;
        }

        .popup_Container {
            background-color: #99A9B3;
            border: 2px solid #000000;
            padding: 0px 0px 0px 0px;
        }

        .popup_Titlebar {
            background: url(../Images/titlebar_bg.jpg);
            height: 29px;
        }

        .ModalPopupBG {
            background-color: #666699;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        .TitlebarLeft {
            float: left;
            padding-left: 5px;
            padding-top: 5px;
            font-family: Arial, Helvetica, sans-serif;
            font-weight: bold;
            font-size: 12px;
            color: #FFFFFF;
        }

        .TitlebarRight {
            background: url(../Images/cross_icon_normal.png);
            background-position: right;
            background-repeat: no-repeat;
            height: 15px;
            width: 16px;
            float: right;
            cursor: pointer;
            margin-right: 5px;
            margin-top: 5px;
        }
    </style>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(cod1, cod2) {
            window.parent.document.getElementById('Hiddeni2').value = cod1;
            window.parent.document.getElementById('Hiddeni3').value = cod2;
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
                                Listado Rubros
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                            </div>
                        </div>

                        <table>
                            <tr>
                                <td>
                                    <strong>Por Descripcion:
                                    </strong>
                                </td>
                                <td>
                                    <asp:RadioButton ID="rdDescripcion" runat="server" GroupName="ban" Checked="true" />
                                </td>

                                <td rowspan="2">
                                    <asp:TextBox ID="txtFiltro" runat="server" Width="128px"></asp:TextBox>
                                </td>

                                <td rowspan="2">
                                    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Buscar.." />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <strong>Por Codigo de Rubro:
                                    </strong>
                                </td>
                                <td>
                                    <asp:RadioButton ID="rdCod" runat="server" GroupName="ban" />
                                </td>
                            </tr> 
                            <tr>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Periodo: " Font-Bold="True"></asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlPeriodo" runat="server"></asp:DropDownList>
                                </td>
                            </tr>                           
                        </table>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                                    <asp:Label ID="lblInstitucion" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblCodigoPeriodo" runat="server" Visible="False"></asp:Label>
                                </td>
                            </tr>
                        </table>




                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                                    ForeColor="#333333" GridLines="None"
                                    Style="font-size: small"
                                    OnRowCommand="GridView1_RowCommand" Width="100%" EmptyDataText="No existe registro de rubros...">
                                    <AlternatingRowStyle BackColor="White" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Institucion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInstitucion" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_UNID_EDUCA") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                            <ControlStyle Width="200px" />
                                            <FooterStyle Width="200px" />
                                            <HeaderStyle Width="200px" />
                                            <ItemStyle Width="200px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod. Periodo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodo" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("PER_CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cod. Rubro">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRubro" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_RUBRO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Descripcion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcion" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("DESCRIPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IVA">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIVA" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("GENERA_IVA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:ButtonField CommandName="salir" Text="Seleccionar">
                                            <ControlStyle Width="100px" />
                                            <FooterStyle Width="100px" />
                                            <HeaderStyle Width="100px" />
                                            <ItemStyle Width="100px" />
                                        </asp:ButtonField>
                                    </Columns>
                                    <EditRowStyle BackColor="#2461BF" />
                                    <FooterStyle BackColor="#0A246A" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#0A246A" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#EFF3FB" />
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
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
