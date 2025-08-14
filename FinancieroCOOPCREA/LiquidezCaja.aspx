<%@ Page Language="C#" Title="Liquidez de Caja" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="LiquidezCaja.aspx.cs" Inherits="LiquidesCaja" Culture="es-ES" UICulture="auto"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="LIQUIDEZ DE CAJA" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                <div class="col-1">
                    <asp:Label ID="Label3" runat="server" Text="Moneda : "></asp:Label>
                </div>

                <div class="col-2">
                    <asp:TextBox ID="txtCodMoneda" runat="server" CssClass="col-2"></asp:TextBox>
                    <asp:DropDownList ID="ddlMoneda" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>

                <div class="col-1">
                    <asp:Label ID="Label2" runat="server" Text="Fecha : "></asp:Label>
                </div>

                <div class="col-2">
                    <asp:TextBox ID="txtFecha" runat="server" AutoPostBack="True" OnTextChanged="txtFecha_TextChanged" CssClass="col-4"></asp:TextBox>
                    <asp:MaskedEditExtender ID="txtFecha_MaskedEditExtender"
                        Mask="99/99/9999"
                        MaskType="Date"
                        runat="server" TargetControlID="txtFecha">
                    </asp:MaskedEditExtender>

                    <asp:CalendarExtender ID="txtFecha_CalendarExtender"
                        runat="server"
                        Enabled="true"
                        Format="dd/MM/yyyy"
                        PopupButtonID="Image5"
                        TargetControlID="txtFecha">
                    </asp:CalendarExtender>

                    <asp:Image ID="Image5" runat="server"
                        ImageUrl="~/Images/Calendar_scheduleHS.png" Style="width: 16px" />
                </div>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <asp:TabContainer ID="TabContainer1" runat="server" Height="350px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                 

                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="LIQUIDEZ CAJA">
                        <ContentTemplate>
                            <div class="col-10 flex flex-just-center" style="display: none">
                                <div class="col-3 caja">
                                    <asp:Button ID="btnLiquidezGeneral" runat="server" Text="LIQUIDEZ GENERAL" OnClick="btnLiquidezGeneral_Click" CssClass="col-10" style="display: none"/>
                                </div>
                            </div>

                            <asp:Panel ID="Panel2" CssClass="tablaFija" runat="server" ScrollBars="Auto" Height="245px" Style="margin-top: 5px">
                                <asp:GridView ID="grdDetalleTodasSucursales" runat="server" CssClass="table"
                                    HeaderStyle-CssClass="tableHeader table-header color-high-blue bg-high-blue"
                                    Width="100%" EmptyDataText="No hay Datos..." AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo Sucursal">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToCodSucGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Sucursal">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToNomSucGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SUCURSAL")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Codigo Usuario">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToCodUsuaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToNomUsuaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Rol">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToRolUsuaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ROL")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha Aper.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToFechaAUsuaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_APERTURA")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Apertura">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToAperEfecGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "APERTURA_EFECTIVO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Saldo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToSaldoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SALDO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha Cierre">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetToF_cie_GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_CIERRE")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Cierre">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDetTo_CIE_GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CIERRE")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>

                            <div class="col-10 flex flex-align-items-center flex-just-end" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label8" runat="server" Text="TOTAL APERTURA: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    <asp:TextBox ID="txtAperturaGeneral" runat="server" ReadOnly="True" CssClass="txt-medium txt-align-right" Font-Bold="true" ForeColor="#000066"></asp:TextBox>

                                </div>
                                <div class="col-3">
                                    <asp:Label ID="Label9" runat="server" Text="TOTAL SALDO: " Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    <asp:TextBox ID="txtSaldoGeneral" runat="server" ReadOnly="True" CssClass="txt-medium txt-align-right" Font-Bold="true" ForeColor="#000066"></asp:TextBox>

                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>                    
                </asp:TabContainer>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
