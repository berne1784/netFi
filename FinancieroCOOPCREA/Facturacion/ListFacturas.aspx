<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="ListFacturas.aspx.cs" Inherits="Facturacion_ListFacturas" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('txtRucEmp1').value = me;
            window.parent.document.getElementById('btnOkay1').click();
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

        $(document).ready(function () {
            tablaFija();
        });
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="modal-container col-5">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Listado Facturas</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButton ID="rnom" runat="server" CssClass="txt-small" Checked="True" GroupName="ban" Text="por Nombre   " />
                            <br />
                            <asp:RadioButton ID="rced" runat="server" CssClass="txt-small" GroupName="ban" Text="Ruc / Cédula" />
                        </div>

                        <div class="col-3">
                            <asp:TextBox ID="txtfiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" Text="Buscar" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="tablaFija" style="width: 100%; height: 300px; overflow: scroll; margin-top:5px">
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <asp:GridView ID="grdfacturas" runat="server" AutoGenerateColumns="False"
                                    CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                    OnRowCommand="grdfacturas_RowCommand1" Width="100%">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Nombre o Razon Social">
                                            <ItemTemplate>
                                                <asp:Label ID="txtRazSocialComp" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("RazonSocialComprador") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Identificacion">
                                            <ItemTemplate>
                                                <asp:Label ID="txtidentificacion" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("identificacionComprador") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Emision">
                                            <ItemTemplate>
                                                <asp:Label ID="txtFechaEmsion" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("fechaemision") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ControlStyle Width="200px" />
                                            <FooterStyle Width="200px" />
                                            <HeaderStyle Width="200px" />
                                            <ItemStyle Width="200px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RUC/EMP" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="txtRucEmp" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("ruc_empresa") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estab">
                                            <ItemTemplate>
                                                <asp:Label ID="txtEstablecimeinto" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("establecimiento") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Doc." Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="txtDocumento" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("documento") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PuntoE">
                                            <ItemTemplate>
                                                <asp:Label ID="txtPuntoEmision" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("puntoemision") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="secuencial">
                                            <ItemTemplate>
                                                <asp:Label ID="txtSecuencial" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("secuencial") %>'></asp:Label>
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
                            </asp:View>
                        </asp:MultiView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
