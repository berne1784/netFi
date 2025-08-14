<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="lstCompras.aspx.cs" Inherits="Compras_lstCompras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('hddNumero').value = me;
            window.parent.document.getElementById('btnOkay1').click();
        }
        function cancel1() {
            window.parent.document.getElementById('Cancelar').click();
            //btnCancel1
        }

        function cancel() {
            window.parent.document.getElementById('btnCancel1').click();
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
                <div class="modal-header">
                    <div>
                        <h3>Busqueda de Facturas</h3>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label1" runat="server" CssClass="col-10 flex flex-just-center" Text="Tipo de Busqueda"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-4 flex flex-just-center">
                            <asp:RadioButtonList ID="optOpcion" runat="server" RepeatDirection="Horizontal" CssClass="col-6 txt-small">
                                <asp:ListItem Selected="True" Value="P">Proveedor</asp:ListItem>
                                <asp:ListItem Value="F">Fecha</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-4">
                            <asp:Label ID="Label2" runat="server" Text="Proveedor"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodProv" runat="server" AutoPostBack="True" CssClass="col-2" Font-Bold="True" OnTextChanged="txtCodProv_TextChanged"></asp:TextBox>
                            <asp:DropDownList ID="ddlNomProv1" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlNomProv1_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Inicial"></asp:Label>
                            <br />
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Fecha Final"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" CssClass="col-10" Text="Buscar" />
                        </div>
                    </div>

                    <div class="tablaFija" style="height: 415px; width:100%; margin-top: 20px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdDatos" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server" AutoGenerateColumns="false" EmptyDataText="No se ha encontrado ningun registro..." CssClass="table col-10" OnRowCommand="grdDatos_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Número">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroGRD" Text='<%# Eval("CCOM_DOCUMENTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Factura">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFacturaGRD" Text='<%# Eval("factura") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaGRD" Text='<%# Convert.ToDateTime(Eval("CCOM_FECHA_REGISTRO")).ToShortDateString() %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="TOTAL">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalGRD" Text='<%# Eval("CCOM_TOTAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
