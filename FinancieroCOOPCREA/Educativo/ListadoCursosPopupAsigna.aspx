<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListadoCursosPopupAsigna.aspx.cs" Inherits="Educativo_ListadoCursosPopup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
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
<body>
    <form id="form1" runat="server">
    <div style="height: 315px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="popup_Container">
                        <div class="popup_Titlebar" id="PopupHeader">
                            <div class="TitlebarLeft">
                                Listado Alumnos
                            </div>
                            <div class="TitlebarRight" onclick="cancel();">
                            </div>
                        </div>

                        <table>
                            <tr>
                                <td>

                                    <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" TextAlign="Left">
                                        <asp:ListItem Selected="True" Value="C">Por Codigo Curso: </asp:ListItem>
                                        <asp:ListItem Value="N">Por Descripción: </asp:ListItem>
                                    </asp:RadioButtonList>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtFiltro" runat="server" Width="128px"></asp:TextBox>

                                </td>
                                <td>

                                    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Buscar.." />

                                </td>
                            </tr>
                        </table>
                        <table width="100%">
                            <tr>
                                <td align="center">

                                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

                                    <asp:Label ID="lblCodInstitucion" runat="server" Visible="False"></asp:Label>

                                </td>
                            </tr>
                        </table>
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                                    ForeColor="#333333" GridLines="None"
                                    Style="font-size: small"
                                    OnRowCommand="GridView1_RowCommand" Width="100%" EmptyDataText="No existen registros de Alumnos...">
                                    <AlternatingRowStyle BackColor="White" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodC" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_CURSO") %>' Width="40px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ins.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUE" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_UNID_EDUCA") %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Per.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodoC" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("PER_CODIGO") %>' Width="30px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nivel">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNivel" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("NIVEL") %>' Width="30px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Tutor" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTutor" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("TUTOR") %>' Width="100px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Descripcion 1" Visible="true" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcion1" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("DESCRIPCION") %>' Width="100px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Descripcion 2" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcion2" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("DESCRIPCION2") %>' Width="100px"></asp:Label>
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
