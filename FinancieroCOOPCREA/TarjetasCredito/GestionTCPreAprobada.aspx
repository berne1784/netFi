<%@ Page Title="Getión TC Pre Aprobadas" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="GestionTCPreAprobada.aspx.cs" Inherits="TarjetasCredito_GestionTCPreAprobada" EnableEventValidation="false" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">

        function CargarDatos() {
           <%-- __doPostBack("<%= Button1.UniqueID %>", "");--%>
        }

        function Cancelari() {
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelC').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div>
                <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnConsultas_Click1" Visible="false" EnableViewState="False" />
            </div>

            <div class="col-10 flex flex-just-center flex-align-content-center">

                <asp:Label ID="Label1" runat="server" Text="Gestión Tarjetas de Crédito Preaprobadas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10  flex flex-just-center flex-align-content-center">

                <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 450px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdSDTDATOS" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro."
                        OnRowCommand="grdSDTDATOS_RowCommand">

                        <Columns>
                            <asp:TemplateField HeaderText="Tipo de Solicitud">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipoSolicitud" Text='<%# Bind ("TipoSolicitud") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Marca">
                                <ItemTemplate>
                                    <asp:Label ID="lblMarca" Text='<%# Bind ("Marca") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodSocio" Text='<%# Bind ("CodSocio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblSocio" Text='<%# Bind ("Socio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Agencia">
                                <ItemTemplate>
                                    <asp:Label ID="lblAgencia" Text='<%# Bind ("Agencia") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cupo Preaprobado">
                                <ItemTemplate>
                                    <asp:Label ID="lblCupoPreaprobado" Text='<%# Bind ("CupoPreaprobado") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Correo Electrónico">
                                <ItemTemplate>
                                    <asp:Label ID="lblCupoEmail" Text='<%# Bind ("Email") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Número de celular">
                                <ItemTemplate>
                                    <asp:Label ID="lblCelular" Text='<%# Bind ("NumeroCelular") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CodigoSucursal" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSucursal" Text='<%# Bind ("CodigoSucursal") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Id Solicitud" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblIdSolicitud" Text='<%# Bind ("lblIdSolicitud") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Desea la TC">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbxSIGRD" runat="server" Text=" SI" AutoPostBack="true" OnCheckedChanged="aceptaTarjeta" CssClass="acordeon-blue-grey" />
                                    <asp:CheckBox ID="cbxNOGRD" runat="server" Text=" NO" AutoPostBack="true" OnCheckedChanged="noAceptaTarjeta" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%--<asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                            <ItemStyle Width="60px" CssClass="txt-small" />
                        </asp:ButtonField>--%><%--<asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                            <ItemStyle Width="60px" CssClass="txt-small" />
                        </asp:ButtonField>--%>
                        </Columns>
                    </asp:GridView>
                </div>
                <!-- </div> -->

                <%--Modal para Crear la Solicitud de la TC--%>
                <asp:LinkButton ID="Linkbtn" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
                <asp:ModalPopupExtender
                    ID="mdlGestionTCPreaprobada"
                    runat="server"
                    TargetControlID="Linkbtn"
                    BackgroundCssClass="ModalPopupBG"
                    PopupControlID="pnlPreaprobados"
                    CancelControlID="btnCancelC"
                    OkControlID="btnOkayC"
                    Drag="true">
                </asp:ModalPopupExtender>

                <div class="popup_Buttons" style="display: none">
                    <input id="btnOkayC" value="Done" type="button" />
                    <input id="btnCancelC" value="Cancel" type="button" />
                </div>

                <div id="pnlPreaprobados" style="display: none;">
                    <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                </div>

                <asp:LinkButton ID="lnkNOTC" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
                <asp:ModalPopupExtender
                    ID="mdlNOGestionTC"
                    runat="server"
                    TargetControlID="lnkNOTC"
                    BackgroundCssClass="ModalPopupBG"
                    PopupControlID="pnlGestionTCNO"
                    CancelControlID="btnCancelC"
                    OkControlID="btnOkayC"
                    Drag="true">
                </asp:ModalPopupExtender>

                <asp:Panel ID="pnlGestionTCNO" runat="server" CssClass="modal" Style="display: none">
                    <div class="modal-container col-2">
                        <div class="modal-content col-4">
                            <div class="txt-align-center">
                                <table id="tblGestionNo">
                                    <div id="QrPopupHeader" class="modal-header">
                                        <tr>
                                            <td>
                                                <div>
                                                    <h5>Tarjeta en Gestión: </h5>
                                                </div>
                                            </td>
                                            <td>
                                                <div>
                                                    <asp:DropDownList ID="ddlNoGestionTC" runat="server" AutoPostBack="false" Style="width=100%;" CssClass="chzn-select input" OnSelectedIndexChanged="ddlNoGestionTC_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </td>
                                        </tr>
                                    </div>

                                    <tr>
                                        <th colspan="2" style="width: 100%;">
                                            <asp:TextBox ID="txtObservacionNO" runat="server" TextMode="MultiLine" Style="width: 100%"></asp:TextBox>
                                        </th>
                                    </tr>
                                    <tr>
                                        <th colspan="2" style="align-items: center;">
                                            <asp:Button ID="btnGuardarNO" runat="server" Text="Guardar" OnClick="btnGuardarNO_Click" />
                                            <asp:Button ID="btnCancelarNO" runat="server" Text="Cancelar" OnClick="btnCancelarNO_Click" Style="background-color: red;" />
                                        </th>
                                    </tr>

                                </table>
                            </div>
                        </div>

                        <div style="display: none">
                            <input id="btnCancelpnl" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                        </div>
                    </div>
                </asp:Panel>

                <div>
                    <asp:Label ID="lblTipoSolicitud" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblCodigoSocio" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblSocio" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblCodigoSucursal01" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblIdSolicitudAux" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblCupoPreaprobado" runat="server" Visible="false"></asp:Label>
                </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
