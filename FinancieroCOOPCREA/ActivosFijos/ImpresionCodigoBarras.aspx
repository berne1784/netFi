<%@ Page Language="C#" Title="Impresión de Código de Barras" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ImpresionCodigoBarras.aspx.cs" Inherits="ActivosFijos_ImpresionCodigoBarras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }

        function impresion(sURL, sName, sUID, sConnection, sDeviceType, sProvider, sManuFacturer, sData) {
            var settings = {
                "url": sURL,
                "method": "POST",
                "timeout": 0,
                "crossDomain": true,
                "headers": {
                    "Content-Type": "application/json",
                    "Access-Control-Allow-Origin":"*"
                },
                "data": JSON.stringify({
                    "device": {
                        "name": "" + sName + "",
                        "uid": "" + sUID + "",
                        "connection": "" + sConnection + "",
                        "deviceType": "" + sDeviceType + "",
                        "version": 2,
                        "provider": "" + sProvider + "",
                        "manufacturer": "" + sManuFacturer + ""
                    },
                    "data": "" + sData + ""
                }),
            };
            $.ajax(settings).done(function (response) {
                console.log(response);
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosBienes();
            setScrollPosBienesImpresion();
        }
        //*******************************
        function saveScrollPosBienes() {
            try {
                document.getElementById("<%=scrollPosBienes.ClientID%>").value = document.getElementById("divBienes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienes() {
            try {
                document.getElementById("divBienes").scrollTop = document.getElementById("<%=scrollPosBienes.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienesImpresion() {
            try {
                document.getElementById("<%=scrollPosBienesImpresion.ClientID%>").value = document.getElementById("divBienesImpresion").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesImpresion() {
            try {
                document.getElementById("divBienesImpresion").scrollTop = document.getElementById("<%=scrollPosBienesImpresion.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************
    </script>
    <input type="hidden" id="scrollPosBienes" name="scrollPosBienes" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesImpresion" name="scrollPosBienesImpresion" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label2" runat="server" Text="Tipo de Busqueda"></asp:Label>
                </div>

                <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                    <div class="col-3">
                        <asp:DropDownList ID="ddlFiltro" runat="server" AutoPostBack="True" CssClass="col-9">
                            <asp:ListItem Value="T">TODOS</asp:ListItem>
                            <asp:ListItem Value="COD">CÓDIGO</asp:ListItem>
                            <asp:ListItem Value="DES">DESCRIPCIÓN</asp:ListItem>
                            <asp:ListItem Value="SUC">SUCURSAL</asp:ListItem>
                            <asp:ListItem Value="USU">SUCURSAL</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-3">
                        <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                    </div>

                    <div class="col-3">
                        <asp:DropDownList ID="ddlSucursales" CssClass="col-9" runat="server"></asp:DropDownList>
                    </div>

                    <div class="col-2 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                    </div>

                </div>

                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                    <asp:Label ID="Label3" runat="server" Text="Bienes" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                </div>

                <div style="display: none">
                    <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                    <input id="sNumeroRegistro" type="hidden" />
                </div>
                <div class="col-10" style="display:none">
                    <asp:CheckBox ID="chkSeleccionaTodo" Text="Seleccionar Todo" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="chkSeleccionaTodo_CheckedChanged" runat="server" />
                </div>
                <div class="col-10" style="margin-top: 5px">
                    <div id="divBienes" onscroll="saveScrollPosBienes();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdBienes" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            OnRowDataBound="grdBienes_RowDataBound" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." Width="100%" OnRowCommand="grdBienes_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px" Visible="false">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="agregar" Text="Agregar" />

                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="A/S">
                                    <ItemTemplate>
                                        <asp:Label ID="lblASBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_AS")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Vida Util">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVidaUtiliBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VIDAUTIL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaBienGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "BIE_FECHA")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuarioBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Baja">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBajaBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_BAJA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label1" runat="server" Text="Bienes a Imprimir" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="lblNewDetalle" runat="server"></asp:Label>
                        <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
                    </div>

                    <div id="divBienesImpresion" onscroll="saveScrollPosBienesImpresion();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdBienesImprimir" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                             OnRowCommand="grdBienesImprimir_RowCommand" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." Width="100%">
                            <Columns>
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />

                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoBienGRDIMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescBienGRDIMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="A/S">
                                    <ItemTemplate>
                                        <asp:Label ID="lblASBienGRDIMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_AS")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Vida Util">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVidaUtiliBienGRDIMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VIDAUTIL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaBienGRDIMP" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "BIE_FECHA")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuarioBienGRDIMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorBienGRDIMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Baja">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBajaBienGRDIMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_BAJA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
