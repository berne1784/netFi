<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="GuiasBusqueda.aspx.cs" Inherits="GuiasBusqueda" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hidden1').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="modal-container col-6" runat="server">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>BUSQUEDA GUÍAS DE DEPÓSITO</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10">
                        <div style="overflow-y: scroll; height: 200px" class="tablaFija">
                            <asp:GridView ID="grdGuias" runat="server" AutoGenerateColumns="False"
                                Width="100%" OnRowCommand="grdGuias_RowCommand" CssClass="table" EmptyDataText="No existe guías de depósito..."
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha_Dep_Banco" ItemStyle-Width="100px">
                                        <ItemTemplate>
                                            <asp:Label ID="txtFechaDepBan" runat="server" ReadOnly="true"
                                                Text='<%# Eval("FECHA_DEP_BANCO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Font-Size="8pt" />
                                        <ItemStyle Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Usuario">
                                        <ItemTemplate>
                                            <asp:Label ID="txtUsuario" runat="server" ReadOnly="true"
                                                Text='<%# Eval("NOMBRES") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Font-Size="8pt" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda">
                                        <ItemTemplate>
                                            <asp:Label ID="txtMoneda" runat="server" ReadOnly="true"
                                                Text='<%# Eval("CODIGO_MONEDA") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Font-Size="8pt" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Codigo_Mov">
                                        <ItemTemplate>
                                            <asp:Label ID="txtCodigoMov" runat="server" ReadOnly="true"
                                                Text='<%# Eval("CODIGO_MOVIMIENTO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Font-Size="8pt" />
                                    </asp:TemplateField>
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar"
                                        ItemStyle-Width="100px">
                                        <ItemStyle Width="100px" />
                                    </asp:ButtonField>
                                </Columns>
                                <EditRowStyle Font-Size="8pt" />
                                <EmptyDataRowStyle Font-Size="6pt" />
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="USUARIO : "></asp:Label>
                        </div>

                        <div class="col-8">
                            <asp:TextBox ID="txtUsuario" Width="82px" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col- flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="FECHA : "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFecha" Width="82px" runat="server"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="txtFecha" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20px" Width="20px" />
                            <asp:CalendarExtender ID="txtFecha_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecha" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="caja col-2">
                            <asp:Button ID="btnBuscar" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" runat="server" CssClass="col-10 bg-high-blue" Text="Buscar" OnClick="btnBuscar_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
