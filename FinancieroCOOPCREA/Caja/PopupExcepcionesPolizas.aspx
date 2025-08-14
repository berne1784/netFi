<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupExcepcionesPolizas.aspx.cs" Inherits="Caja_PopupExcepcionesPolizas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function cancel() {
            window.parent.document.getElementById('btnCancelEx').click();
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
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }

        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }

        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-5">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>EXCEPCIONES DE POLIZAS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div style="display:none">
                        <asp:Label ID="lblCodigoPlazo" runat="server"></asp:Label>
                        <asp:Label ID="lblCodigoSucursal" runat="server"></asp:Label>
                    </div>
                    <div class="col-10 flex">
                        <div id="divScroll" onscroll="saveScrollPos();" style="height: 300px; width: 100%; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdExcepciones" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No se ha encontrado ningun registro...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDEXCEP" Text='<%# Eval("codigo_socio") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreSocioGRDEXCEP" Text='<%# Eval("socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoPlazoGRDEXCEP" Text='<%# Eval("codigo_plazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Capital">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCapitalGRDEXCEP" Text='<%# Eval("capital") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Plazo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasPlazoGRDEXCEP" Text='<%# Eval("diasplazo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa Int.Param." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaInteresParametrosGRDEXCEP" Text='<%# Eval("tasa_int_parametros") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tasa Int.Prop." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTasaInteresPropuestaGRDEXCEP" Text='<%# Eval("tasa_int_propuesta") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuarioGRDEXCEP" Text='<%# Eval("codigo_usuario_soli") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreUsuarioGRDEXCEP" Text='<%# Eval("usuario_solicita") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDEXCEP" Text='<%# Eval("observac_excepcion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDEXCEP" Text='<%# Eval("codigo_sucursal") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreSucursalGRDEXCEP" Text='<%# Eval("sucursal") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
