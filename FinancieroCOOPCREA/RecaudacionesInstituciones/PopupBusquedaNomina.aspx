<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupBusquedaNomina.aspx.cs" Inherits="RecaudacionesInstituciones_PopupBusquedaNomina" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(cod1, cod2) {
            window.parent.document.getElementById('Hiddeni').value = cod1;
            window.parent.document.getElementById('Hiddeni1').value = cod2;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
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
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Busqueda Nominas</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-3">
                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                <div class="col-5">
                                    <asp:Label ID="Label1" runat="server" Text="Por Apellido:"></asp:Label>
                                </div>
                                <div class="col-1">
                                    <asp:RadioButton ID="rdNom" runat="server" CssClass="txt-small col-10" GroupName="ban" Checked="True" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                <div class="col-5">
                                    <asp:Label ID="Label2" runat="server" Text="Por Identificación:"></asp:Label>
                                </div>
                                <div class="col-1">
                                    <asp:RadioButton ID="rdId" runat="server" GroupName="ban" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                <div class="col-5">
                                    <asp:Label ID="Label3" runat="server" Text="Por Código:"></asp:Label>
                                </div>
                                <div class="col-1">
                                    <asp:RadioButton ID="rdCod" runat="server" GroupName="ban" />
                                </div>
                            </div>
                        </div>

                        <div class="col-7 flex flex-wrap flex-align-items-center">
                            <div class="col-3">
                                <asp:TextBox ID="txtFiltro" CssClass="col-10" runat="server" Width="128px"></asp:TextBox>
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="Button1" runat="server" CssClass="col-10" OnClick="Button1_Click" Text="Buscar" />
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblCodInstitucion" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="tablaFija" style="overflow-y: scroll; height: 300px">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                                CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                OnRowCommand="GridView1_RowCommand" Width="100%" EmptyDataText="No existen registros...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Ins.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodInst" runat="server" ReadOnly="true"
                                                Text='<%# Eval("CODIGO_INSTITUCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Código Persona">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoPersonaGRD" runat="server" ReadOnly="true"
                                                Text='<%# Eval("CODIGO_PERSONA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumIdentificacionGRD" runat="server" ReadOnly="true"
                                                Text='<%# Eval("NUMERO_IDENTIFICACION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nombres">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombresGRD" runat="server" ReadOnly="true"
                                                Text='<%# Eval("NOMBRES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRD" runat="server" ReadOnly="true"
                                                Text='<%# Eval("VALOR_TOTAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Fec. Vigencia">
                                        <ItemTemplate>
                                            <%--<asp:Label ID="lblFechavigencia" runat="server" ReadOnly="true"  Text='<%# Eval("FECHA_VIGENCIA_FIN") %>'></asp:Label>--%>
                                            <asp:Label ID="lblFechaVigenciaGRDRECAU" runat="server" ReadOnly="true" Text='<%# Convert.ToDateTime(Eval("fecha_vigencia_fin")).ToString("dd/MM/yyyy")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblestado" runat="server" ReadOnly="true"
                                                Text='<%# Eval("EST") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar">
                                        <ControlStyle Width="100px" />
                                        <FooterStyle Width="100px" />
                                        <HeaderStyle Width="100px" />
                                        <ItemStyle Width="100px" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
