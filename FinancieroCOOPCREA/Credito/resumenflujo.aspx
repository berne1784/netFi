<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="resumenflujo.aspx.cs" Inherits="Credito_resumenflujo" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function cancel() {
            window.parent.document.getElementById('btnCancel4').click();
        }
        function DoCalculation(Lbl1, Txt1, Txt2, Lbl2) {
            Txt1 = document.getElementById(Txt1);
            Txt2 = document.getElementById(Txt2);
            Lbl1 = document.getElementById(Lbl1);
            Lbl2 = document.getElementById(Lbl2);
            try {
                Lbl2.innerHTML = (parseFloat(Txt1.value) - parseFloat(Txt2.value)) + parseFloat(Lbl1.innerHTML);
            }
            catch (err) {
                Lbl2.innerHTML = 0;
            }
        }

        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function DoCalculationuf(Lbl11, Txt11, Txt22, Lbl22, Txt33, Lbl33) {
            Txt11 = document.getElementById(Txt11);
            Txt22 = document.getElementById(Txt22);
            Txt33 = document.getElementById(Txt33);
            Lbl11 = document.getElementById(Lbl11);
            Lbl22 = document.getElementById(Lbl22);
            Lbl33 = document.getElementById(Lbl33);
            try {
                Lbl22.innerHTML = (parseFloat(Txt11.value) - parseFloat(Txt22.value)) + parseFloat(Lbl11.innerHTML);
            }
            catch (err) {
                Lbl22.innerHTML = 0;
            }
            if (Txt33.value == '')
                Txt33.value = 0;
            try {
                Lbl33.innerHTML = parseFloat(Lbl22.innerHTML) * (100 * Txt33.value) / 100;
            }
            catch (err) {
                Lbl33.innerHTML = 0;
            }
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="modal-container col-9">
                <div class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>Flujo de Ingresos</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label8" runat="server" Text="RESUMEN DE FLUJO DE INGRESOS"></asp:Label>
                        </div>
                        <div class="col-8 flex">
                            <div style="width: 100%; height: 220px; overflow: scroll;">
                                <asp:GridView ID="grdResumeFlujoIngresos" runat="server" AutoGenerateColumns="False"
                                    CellPadding="4" ForeColor="#333333" GridLines="None" Style="font-size: xx-small"
                                    Width="100%" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                    OnRowDataBound="grdResumeFlujoIngresos_RowDataBound" EmptyDataText="No hay datos..">
                                    <AlternatingRowStyle BackColor="White" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cuo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCuotas" Text='<%# Bind("orden") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ventas">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVentas" Text='<%# Bind("ingresos_ventas") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Costos">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCostos" Text='<%# Bind("costos") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Util. Op">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUtilOp" Text='<%# Bind("Utilidad_Operativa") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ing. Fin.">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtIngFin" Text='<%# Bind("ingresos_financiamiento") %>' runat="server" Width="50px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Egr. Fin">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEgrFin" Text='<%# Bind("egresos_financiamiento") %>' runat="server" Width="50px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Util Neg">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUtilNegFlujo" Text='<%# Bind("utilidad_Negocio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ing. U.F.">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtIngUF" Text='<%# Bind("ingresos_unidad_familiar") %>' runat="server" Width="50px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Gto. U. F.">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtGtoUF" Text='<%# Bind("egresos_unidad_familiar") %>' runat="server" Width="50px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Dispon.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDispo" Text='<%# Bind("Disponible") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Capac. Pag.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCapcPag" Text='<%# Bind("capacidad_pago") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EditRowStyle BackColor="#2461BF" />
                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#EFF3FB" />
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                </asp:GridView>

                            </div>
                        </div>

                        <div class="col-2">
                            <div class="col-10 txt-align-center">
                                <asp:Label ID="Label7" runat="server" CssClass="col-10" Text="INGRESO CASTIGO %"></asp:Label>
                            </div>
                            <div class="col-10 txt-align-center">
                                <asp:TextBox ID="txtCastigo" runat="server" OnBlur="CargarDatos()"></asp:TextBox>
                                <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" CssClass="col-10" Style="display: none;" />
                            </div>
                            <div class="col-10 txt-align-center">
                                <div>
                                    <asp:Label ID="lblMoneda" runat="server"></asp:Label>
                                </div>
                                <div>
                                    <asp:Label ID="lblNumCredito" runat="server"></asp:Label>
                                </div>
                                <div>
                                    <asp:Label ID="lblCodigoCliente" runat="server"></asp:Label>
                                </div>
                                <div>
                                    <asp:Label ID="lblCantSolicitada" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdRefrescarDatos" runat="server" Text="Refrescar Datos" CssClass="col-10" OnClick="cmdRefrescarDatos_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <div class="col-10 txt-align-left">
                            <asp:Label ID="Label1" runat="server" Text="TABLA DE AMORTIZACION MODIFICADA"></asp:Label>
                        </div>
                        <div class="col-8 flex">
                            <div style="width: 100%; height: 220px; overflow: scroll;">
                                <asp:GridView ID="grdTablaAmortizacionModificada" runat="server" CellPadding="4" ForeColor="#333333"
                                    GridLines="None" Width="100%" AutoGenerateColumns="False" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                    Style="font-size: xx-small" OnSelectedIndexChanged="grdTablaAmortizacionModificada_SelectedIndexChanged" EmptyDataText="No hay datos...">
                                    <AlternatingRowStyle BackColor="White" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Orden">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigo" Text='<%# Bind("orden") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFecha" Text='<%# Bind("fecha") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Dias Int.">
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Saldo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaldo" Text='<%# Bind("saldo") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Capital">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCapital" Text='<%# Bind("capital") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Interes">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInteres" Text='<%# Bind("interes") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Rubros">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRubros" Text='<%# Bind("rubros") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTotal" Text='<%# Bind("total") %>' runat="server" Width="50px"></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <EditRowStyle BackColor="#2461BF" />
                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#EFF3FB" />
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-2">
                            <div class="col-10 txt-align-center">
                                <asp:Label ID="Label6" runat="server" Text="OPCIONES"></asp:Label>
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdCargartablaOriginal" runat="server" Text="Cargar Tabla Original" CssClass="col-10" OnClick="cmdCargartablaOriginal_Click" />
                            </div>
                            <div class="col-10 caja">
                                <asp:Button ID="cmdGrabartablaModificada" runat="server" Text="Grabar Tabla Modificada" CssClass="col-10" OnClick="cmdGrabartablaModificada_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="col-10">
                        <div class="col-8 flex flex-just-s-between">
                            <div class="txt-align-center">
                                <asp:Label ID="Label5" runat="server" Text="Capital"></asp:Label>
                                <br />
                                <asp:Label ID="lblTotalCapital" runat="server"></asp:Label>
                            </div>
                            <div class="txt-align-center">
                                <asp:Label ID="Label4" runat="server" Text="Interes"></asp:Label>
                                <br />
                                <asp:Label ID="lblTotalInteres" runat="server"></asp:Label>
                            </div>
                            <div class="txt-align-center">
                                <asp:Label ID="Label3" runat="server" Text="Rubros"></asp:Label>
                                <br />
                                <asp:Label ID="lblTotalRubros" runat="server"></asp:Label>
                            </div>
                            <div class="txt-align-center">
                                <asp:Label ID="Label2" runat="server" Text="Total"></asp:Label>
                                <br />
                                <asp:Label ID="lblTotalTotal" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="col-2">
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
