<%@ Page Language="C#" Title="Castigo de Cartera Masivo" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CastigoCarteraMasivo.aspx.cs" Inherits="Credito_CastigoCarteraMasivo" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex1) { }
        }

        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Castigo de Cartera Masivo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 caja">
                <div class="col-10">
                    <asp:CheckBox ID="chkSeleccionarTodos" Text="Seleccionar Todo" TextAlign="Right" OnCheckedChanged="chkSeleccionarTodos_CheckedChanged" AutoPostBack="true" CssClass="txt-small" runat="server" />
                </div>
                <div id="divScroll" onscroll="saveScrollPos();" style="height: 400px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                    <asp:GridView ID="grdCastigoCartera" AutoGenerateColumns="false" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server">
                        <Columns>
                            <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelec" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelec_CheckedChanged" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Codigo Sucursal">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSucursalGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Número ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroIDGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "IDENTIFICACION")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSocioGRDCASCAR" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOCIO")%> '></asp:Label>
                                    <asp:Label ID="lblNombreSocioGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Saldo Capital">
                                <ItemTemplate>
                                    <asp:Label ID="lblSaldoCapitalGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SALDO_CAPITAL")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Valor Real">
                                <ItemTemplate>
                                    <asp:Label ID="lblValorCapitalGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_REAL")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="# Operación">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroOperacionGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_CREDITO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Días Atraso">
                                <ItemTemplate>
                                    <asp:Label ID="lblDiasAtrasoGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_ATRASO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Usuario">
                                <ItemTemplate>
                                    <asp:Label ID="lblUsuarioGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Oficial">
                                <ItemTemplate>
                                    <asp:Label ID="lblOficialGRDCASCAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OFICIAL")%> '></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="col-10 flex flex-just-center">
                <div class="col-5">
                    <asp:Label ID="Label2" runat="server" Text="Total Saldo Capital" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10 flex flex-just-center"></asp:Label>
                    <br />
                    <asp:Label ID="lblTotalSaldoCapital" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10 flex flex-just-center"></asp:Label>
                </div> 
            </div>
            <div class="col-10 flex flex-just-center" style="margin-top:5px">
                <div class="col-2 caja">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                </div>
                <div class="col-2 caja">
                    <asp:Button ID="btnGenerarExcel" runat="server" Text="Generar Excel" CssClass="col-10" OnClick="btnGenerarExcel_Click" />
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
