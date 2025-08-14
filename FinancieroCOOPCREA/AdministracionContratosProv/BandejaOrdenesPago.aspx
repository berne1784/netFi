<%@ Page Language="C#" Title="Bandeja Ordenes de Pago" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaOrdenesPago.aspx.cs" Inherits="AdministracionContratosProv_BandejaContratosCancelacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <script type="text/javascript">
        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });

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
            setScrollPosContratosCan();
        }

        /******************************************/

        function saveScrollPosContratosCan() {
            try {
                document.getElementById("<%=scrollPosContratosCan.ClientID%>").value = document.getElementById("divScrollContratosCan").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContratosCan() {
            try {
                document.getElementById("divScrollContratosCan").scrollTop = document.getElementById("<%=scrollPosContratosCan.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

    </script>
    <input type="hidden" id="scrollPosContratosCan" name="scrollPosContratosCan" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 caja flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Ordenes de Pago" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="430px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="ORDENES DE PAGO">
                    <ContentTemplate>
                        <div id="divScrollContratosCan" onscroll="saveScrollPosContratosCan();" class="tablaFija" style="height: 340px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdContratosCancelados" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos..." OnRowCommand="grdContratosCancelados_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:DropDownList AutoPostBack="true" ID="ddlEstadoGRDCONCAN" runat="server" OnSelectedIndexChanged="ddlEstadoGRDCONCAN_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                                <asp:ListItem Value="I">Ingreso Compras</asp:ListItem>
                                                <asp:ListItem Value="C">Cancelar</asp:ListItem>
                                                <asp:ListItem Value="E">Elminado</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacionesGRDCONCAN" Enabled="false" TextMode="MultiLine" MaxLength="600" Height="50px" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoContratoSecuenciaGRDCONCAN" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Proveedor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProveedorSecGRDCONCAN" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreProveedorSecGRDCONCAN" Text='<%# Eval("PROVEEDOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción Contrato">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoContratoGRDCONCAN" Text='<%# Eval("CODIGO_TIPO_CONTRATO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblDescripcionContratoGRDCONCAN" Text='<%# Eval("DESCRIPCION_CONTRATO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Orden Cuota">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOrdenCuotaGRDCONCAN" Text='<%# Eval("ORDEN_CUOTA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDCONCAN" Text='<%# Eval("FECHA_OP") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRDCONCAN" Text='<%# Eval("VALOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Obs.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDCONCAN" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="ingreso_compras" Text="Compras">
                                            <ItemStyle ForeColor="#006600" />
                                        </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="col-10 caja flex flex-just-center">
                            <div class="col-3 caja">
                                <asp:Button ID="btnGuardar" CssClass="col-10" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div style="display:none">
                <asp:Label ID="lblCodigoProveedor" runat="server"></asp:Label>
            </div>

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
                <iframe id="IframeDOCUPDF" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
