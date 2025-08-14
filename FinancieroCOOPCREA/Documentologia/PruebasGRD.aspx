<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="PruebasGRD.aspx.cs" Inherits="Documentologia_PruebasGRD" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
	    function shrinkandgrow(input) {
	        var displayIcon = "img" + input;
	        if ($("#" + displayIcon).attr("src") == "../icon/plus.gif")
            {
                $("#" + displayIcon).closest("tr")
			    .after("<tr><td></td><td colspan = '100%'>" + $("#" + input)
			    .html() + "</td></tr>");
                $("#" + displayIcon).attr("src", "../icon/minus.gif");
            } else
            {
                $("#" + displayIcon).closest("tr").next().remove();
                $("#" + displayIcon).attr("src", "../icon/plus.gif");
		    }
	    }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table>
                <tr>
                    <td>
                        <asp:GridView ID="grdSucursales" runat="server" CssClass="mGrid" AutoGenerateColumns="False" EmptyDataText="No hay Sucursales que Mostrar" OnRowDataBound="grdSucursales_RowDataBound" DataKeyNames="SUCURSAL,CODIGO_AGENCIA">
                            <Columns>
                                <asp:TemplateField ItemStyle-Width="20px">
                                    <ItemTemplate>
                                        <a href="JavaScript:shrinkandgrow('div<%# Eval("SUCURSAL") %>');">
                                            <img alt="Details" id="imgdiv<%# Eval("SUCURSAL") %>" src="../icon/plus.gif" />
                                        </a>
                                        <div id="div<%# Eval("SUCURSAL") %>" style="display: none;">
                                            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" DataKeyNames="SUCURSAL"
                                                HeaderStyle-BackColor="#FFA500" HeaderStyle-ForeColor="White">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sucursal">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSucursalGRDSUCUR1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SUCURSAL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Agencia" Visible="true">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodAgenciaGRDSUCUR1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cod. Empresa" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodEmpresaGRDSUCUR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSucursalGRDSUCUR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSucursalGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SUCURSAL") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Agencia" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodAgenciaGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Agencia" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAgenciaGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"AGENCIA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
