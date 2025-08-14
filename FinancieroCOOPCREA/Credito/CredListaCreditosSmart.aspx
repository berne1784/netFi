<%@ Page Language="C#" Title="Créditos Smart" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredListaCreditosSmart.aspx.cs" Inherits="Credito_CredListaCreditosSmart" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('hidCodigoSocio').value;
            __doPostBack("<%= btnDatsoSocio.UniqueID %>", "");
        }

        function DatosSocio() {
            var sCodigoSocio = document.getElementById('<%=txtCodigoSocio.ClientID %>').value;
            if (sCodigoSocio != 0) {
                __doPostBack("<%= btnDatsoSocio.UniqueID %>", "");
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCreditosSMART();
        }
        //*******************************
        function saveScrollPosCreditosSMART() {
            try {
                document.getElementById("<%=scrollPosCreditosSMART.ClientID%>").value = document.getElementById("divCreditosSMART").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCreditosSMART() {
            try {
                document.getElementById("divCreditosSMART").scrollTop = document.getElementById("<%=scrollPosCreditosSMART.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosCreditosSMART" name="scrollPosCreditosSMART" value="0" runat="server" />
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Créditos Smart" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSocio" runat="server" onBlur="DatosSocio();" CssClass="col-2"></asp:TextBox>
                            <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-6"></asp:TextBox>
                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                            <asp:Button ID="btnDatsoSocio" runat="server" Text="Button" Style="display: none" OnClick="btnDatsoSocio_Click" />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                            </asp:ModalPopupExtender>
                            <input id="hidCodigoSocio" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Inicial:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="TxtFechaInicial" CssClass="col-3" runat="server"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Final:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFechaFinal" CssClass="col-3" runat="server"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-10">
                            <asp:RadioButtonList ID="rblTIpoBusqueda" CssClass="col-10 txt-small" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Selected="True" Value="V">Vigentes</asp:ListItem>
                                <asp:ListItem Value="C">Cancelados</asp:ListItem>
                                <asp:ListItem Value="T">Todos</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <div style="display: none">
                        <asp:Label ID="lblNumeroGRD" runat="server"></asp:Label>
                    </div>
                     <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Lista de Créditos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divCreditosSMART" onscroll="saveScrollPosCreditosSMART();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdDocumentosCreditos" Width="100%" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="false" OnRowCommand="grdDocumentosCreditos_RowCommand" EmptyDataText="No se ha encontrado ningun registro..." runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="# Crédito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNroCreditoGRDDOCCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "numero_credito")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Producto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblProductoGRDDOCCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre_producto")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaGRDDOCCRED" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "fecha_credito")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorGRDDOCCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "monto_solicitado")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Saldo Capital" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbSaldoCapitalGRDDOCCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Saldo_Capital")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado Credito" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbEstadoCreditoGRDDOCCRED" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "estado_cred")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="documentos" Text="Documentos" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:LinkButton ID="LinkButtonDOCUPDF" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
    <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUPDF" runat="server"
        BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUPDF" Drag="true"
        OkControlID="btnOkayDOCUPDF" PopupControlID="PanelDOCUPDF"
        TargetControlID="LinkButtonDOCUPDF">
    </asp:ModalPopupExtender>
    <div class="popup_Buttons" style="display: none">
        <input id="btnOkayDOCUPDF" value="Done" type="button" />
        <input id="btnCancelDOCUPDF" value="Cancel" type="button" />
    </div>
    <input id="hddCodDOCUPDF" type="hidden" />
    <div id="PanelDOCUPDF" style="display: none">
        <iframe id="IframeDOCUPDF" frameborder="0" runat="server" scrolling="auto" style="width: 100%; position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
    </div>

    <div class="popup_Buttons" style="display: none">
        <input id="btnOkay" value="Done" type="button" />
        <input id="btnCancel" value="Cancel" type="button" />
    </div>
    <div id="Panel1" style="display: none;" class="modal">
        <iframe id="frameeditexpanse" src="ListadoSocioPopup.aspx?tipo=1&producto=1&moneda=1&tipopersona=1" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
    </div>
</asp:Content>
