<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoProveedorPopup.aspx.cs" Inherits="ListadoSocio" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('hidCodigoProv').value = me;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Busqueda de Proveedores</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                <asp:ListItem Selected="True" Value="0" Text="Por Nombre"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Por RUC:"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblEtiquetaBusqueda" runat="server"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" CssClass="col-10" Text="Buscar" />
                        </div>
                    </div>

                    <div class="tablaFija" style="overflow-y: scroll; height: 300px">
                        <asp:GridView ID="grdProveedor" runat="server" AutoGenerateColumns="false" CssClass="table" 
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" 
                            EmptyDataText="No se ha encontrado ningun proveedor..." OnRowCommand="grdProveedor_RowCommand" PageIndex="0"
                            allowpaging="true" PageSize="10" OnPageIndexChanging="grdProveedor_PageIndexChanging">
							<HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
							<PagerSettings Mode="Numeric"
								Position="Bottom"
								PageButtonCount="3" />

							<PagerStyle BackColor="LightBlue"
								Height="30px"
								VerticalAlign="Bottom"
								HorizontalAlign="Center" BorderStyle="Groove" />

                            <Columns>
                                <asp:TemplateField HeaderText="Codigo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigo" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="PROV_NOMBRES_RAZON_SOC" HeaderText="Nombre Razon Social" />
                                <asp:BoundField DataField="PROV_NUMERO_IDENTIFICA" HeaderText="Identificacion" />
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
