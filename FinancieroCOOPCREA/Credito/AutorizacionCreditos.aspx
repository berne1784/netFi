<%@ Page Language="C#" Title="Autorización de Créditos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AutorizacionCreditos.aspx.cs" Inherits="Credito_AutorizacionCreditos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscaCredito.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumeroCredito.ClientID %>').value = window.parent.document.getElementById('hidCodigoCredito').value;
            __doPostBack("<%= cmdBuscaCredito.UniqueID %>", "");
        }
        function Cancelar() {
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="AUTORIZACIÓN DE CRÉDITOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Nro. Crédito: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumeroCredito" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscaCredito" runat="server" CssClass="botonesAbrePopUp" Text="..." />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaCredito">
                            </asp:ModalPopupExtender>
                            <input id="hidCodigoCredito" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Socio: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodSocio" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:TextBox ID="txtNomSocio" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Monto Credito:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMontoCredito" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFecha" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Observaciones: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" runat="server" Height="60px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Autoriza Usuario:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodUsuario" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlUsuarios" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="lblEtiestadoCred" runat="server" Text="Estado: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlEstadoCred" CssClass="col-4" runat="server" AutoPostBack="True">
                                <asp:ListItem Value="T">Calificacion Tecnica</asp:ListItem>
                                <asp:ListItem Value="A">Aprobacion</asp:ListItem>
                                <asp:ListItem Value="L">Liquidacion</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <asp:Panel ID="Panel2" CssClass="tablaFija" runat="server" Height="300px" ScrollBars="Vertical">
                        <asp:GridView ID="grdAutorizacion" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white" 
                            Width="100%" OnRowCommand="grdAutorizacion_RowCommand" EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Usuario" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuarioGRDAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usu.al que Auto." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuarioAutoGRDAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "usuario_al_que_autoriza")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Est.Cred." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoCredGRDAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "estado_cred")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Usu.Auto." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuAutorizaGRDAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_usuario_autoriza")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom.Usu.Auto." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomUsuAutorizaGRDAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "usuario_que_autoriza")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Obs" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDAUTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "observaciones")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                    <ItemStyle ForeColor="Red" HorizontalAlign="Center" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
            </div>

            <asp:Button ID="cmdBuscaCredito" runat="server" Text="Button" OnClick="cmdBuscaCredito_Click" Style="display: none" />
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoCreditos.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
