<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupListaExcepcionesCreditos.aspx.cs" Inherits="Credito_PopupListaExcepcionesCreditos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
            <div class="modal-container col-8">
                <div class="modal-header">
                    <div><h2>LISTADO DE EXCEPCIONES DE CRÉDITOS</h2></div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <br />
                        <asp:Label ID="Label1" Font-Bold="true" ForeColor="#000066" Font-Size="15px" runat="server" Text="Número de Crédito: "></asp:Label>
                        <asp:Label ID="lblNumeroCredito" Font-Bold="true" Font-Size="15px" runat="server"></asp:Label>
                        <asp:Label ID="Label2" runat="server" Font-Bold="true" ForeColor="#000066" Style="margin-left: 20px" Font-Size="15px" Text="Socio: "></asp:Label>
                        <asp:Label ID="lblNombreSocio" Font-Bold="true" Font-Size="15px" runat="server"></asp:Label>
                        <br />
                    </div>
                    <div class="col-10 flex">
                        <div id="divScroll" onscroll="saveScrollPos();" style="height: 300px; width: 100%; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdExcepciones" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table" 
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código Empresa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmpresaGRDEXCEP" Text='<%# Eval("CODIGO_EMPRESA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Usuario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuarioGRDEXCEP" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Excepción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoExcepcionGRDEXCEP" Text='<%# Eval("CODIGO_EXCEPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descrip.Excepción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionExcepcionGRDEXCEP" Text='<%# Eval("DESCRIP_EXCEPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Crédito" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDEXCEP" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDEXCEP" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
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
