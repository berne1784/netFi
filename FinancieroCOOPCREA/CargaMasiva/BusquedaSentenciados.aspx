<%@ Page Language="C#" Title="Carga Masiva" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="BusquedaSentenciados.aspx.cs" Inherits="BusquedaSentenciados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .table-header {
            z-index: 10000000
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="108000" runat="server">
    </asp:ScriptManager>
    <script type="text/javascript"> 
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
            setScrollPosOnu();
            setScrollPosEmpresasFantasma();

        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
        }

        function saveScrollPosOnu() {
            document.getElementById("<%=scrollPosOnu.ClientID%>").value = document.getElementById("divScrollOnu").scrollTop;
        }

        function setScrollPosOnu() {
            document.getElementById("divScrollOnu").scrollTop = document.getElementById("<%=scrollPosOnu.ClientID%>").value;
        }
        function saveScrollPosEmpresasFantasma() {
            document.getElementById("<%=scrollPosEmpresasFantasma.ClientID%>").value = document.getElementById("divScrollEmpresasFantasma").scrollTop;
        }

        function setScrollPosEmpresasFantasma() {
            document.getElementById("divScrollEmpresasFantasma").scrollTop = document.getElementById("<%=scrollPosOnu.ClientID%>").value;
        }
        function saveScrollPosSentenciados() {
            document.getElementById("<%=scrollPosEmpresasFantasma.ClientID%>").value = document.getElementById("divScrollSentenciados").scrollTop;
        }

        function setScrollosSentenciados() {
            document.getElementById("divScrollSentenciados").scrollTop = document.getElementById("<%=scrollPosEmpresasFantasma.ClientID%>").value;
        }
        function saveScrollPosPeps() {
            document.getElementById("<%=scrollPosPeps.ClientID%>").value = document.getElementById("divScrollPeps").scrollTop;
        }

        function setScrollosPeps) {
            document.getElementById("divScrollPeps").scrollTop = document.getElementById("<%=scrollPosPeps.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosOnu" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosEmpresasFantasma" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosSentenciados" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosPeps" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
             <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                    <%--<asp:RadioButton ID="rdIdentificacionSen" GroupName="Group4" Text="Identificacion" Value="RD" runat="server" CssClass="col-1" />
                    <asp:RadioButton ID="rdNombresSentenciado" GroupName="Group4" Text="Nombres" Value="RD" runat="server" CssClass="col-1" />--%>
                    <asp:RadioButton ID="rdNumeroIdentificacion" GroupName="Group1" Text="Identificacion" Value="RI" runat="server" CssClass="col-1" />
                    <asp:RadioButton ID="rdNombre" GroupName="Group1" Text="Nombres" Value="RD" runat="server" CssClass="col-1" />
                    <asp:TextBox ID="txtBuscarSentenciado" runat="server" CssClass="col-2"></asp:TextBox>
                    <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                        <asp:Button ID="btnBuscarSentenciado" runat="server" OnClick="btnBuscarSentenciado_Click" Text="Buscar" CssClass="col-5" />
                    </div>
                    <br />
                    <asp:Label ID="lblValidacionSentenciados" runat="server" BackColor="Red"></asp:Label>
                    <br />
                </div>
            </div>

            <asp:Panel runat="server" ID="pnlSentenciados" Visible="false">
                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                    <div class="col-8 caja flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                        <div class="col-8 flex flex-wrap">
                            <asp:Label ID="Label13" runat="server" CssClass="col-1 txt-align-center" Text="Nombres:"></asp:Label>
                            <asp:TextBox ID="txtNombreSentenciadoIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                             <asp:Label ID="Label14" runat="server" CssClass="col-1 txt-align-center" Text="Apellidos:"></asp:Label>
                            <asp:TextBox ID="txtApellidosSentenciadoIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                        <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                            <asp:Label ID="Label15" runat="server" CssClass="col-1 txt-align-center" Text="Nacionalidad:"></asp:Label>
                            <asp:TextBox ID="txtNacionalidadSentenciadoIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                            <div class="col-4"> 

                            </div>
                        </div>

                        <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 1%">
                            <asp:Button ID="btnActualizarSentenciado" runat="server" Text="Actualizar" OnClick="btnActualizarSentenciado_Click" />
                        </div>

                    </div>
            </asp:Panel>
            <div id="divScrollSentenciados" class="tablaFija" onscroll="saveScrollPosSentenciados();" style="height: 80%; overflow: auto; overflow-x: scroll; overflow-y: scroll;" usesubmitbehavior="false">
                <asp:GridView ID="grdSentenciados" AutoGenerateColumns="false" Width="100%" Height="80%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdSentenciados_RowCommand" runat="server">
                    <Columns>
                        <asp:TemplateField HeaderText="Identificacion">
                            <ItemTemplate>
                                <asp:TextBox ID="txtIdentificacionSentenciado" runat="server" Text='<%# Eval("identificacion").ToString().Trim()%>' Enabled="false"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Nombres">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNombresSentenciado" runat="server" Text='<%# Eval("nombres").ToString().Trim() %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Apellidos">
                            <ItemTemplate>
                                <asp:TextBox ID="txtApellidosSentenciado" runat="server" Text='<%# Eval("apellidos").ToString().Trim() %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Nacionalidad">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNacionalidadSentenciado" runat="server" Text='<%# Eval("nacionalidad").ToString().Trim() %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:ButtonField CommandName="Seleccionar" Text="Seleccionar" />
                    </Columns>
                </asp:GridView>
            </div>
            <div class="col-10 flex flex-just-center">
                <asp:Button ID="btnActualizarDatosCargaMasiva" runat="server" Text="Actualiza Carga Masiva" OnClick="btnActualizarDatosCargaMasiva_Click" />
            </div>
        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
