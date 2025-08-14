<%@ Page Title="Permisos para Montos de Crédito" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="~/Mantenimiento/PermisosMontoCredito.aspx.cs" Inherits="Credito_Asignacion" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosUsuarios();
        }

        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divScrollposUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divScrollposUsuarios").scrollTop = document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="MANTENIMIENTO DE PERMISOS PARA CRÉDITO" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Usuario" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollposUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdUsuarios" runat="server" Style="margin-left: 0px"
                                AutoGenerateColumns="False" Width="100%" PageSize="25"
                                CssClass="table" AllowPaging="false" TabIndex="2" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged"
                                OnPageIndexChanging="grdUsuarios_PageIndexChanging">
                                <Columns>
                                    <asp:BoundField DataField="CODIGO_USUARIO" HeaderText="CODIGO">
                                        <HeaderStyle HorizontalAlign="Justify" Height="10px" Width="25PX" />
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="NOMBRES" HeaderText="NOMBRES">
                                        <HeaderStyle HorizontalAlign="Justify" />
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:BoundField>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar">
                                        <ControlStyle Font-Bold="True" ForeColor="#000099" />
                                        <HeaderStyle Width="50px" />
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:CommandField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-1">
                            <asp:Label ID="Label9" runat="server" Text="Usuario:"></asp:Label>
                        </div>
                        <div class="col-9">
                            <asp:Label ID="lblCodUsuario" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                            <asp:Label ID="lblNombres" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label7" runat="server" Text="Accion:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:DropDownList ID="ddlAccion" CssClass="col-9" runat="server" AutoPostBack="True">
                                <asp:ListItem Value="S">Solicitud</asp:ListItem>
                                <asp:ListItem Value="T">Calificación Tecnica</asp:ListItem>
                                <asp:ListItem Value="A">Aprobación</asp:ListItem>
                                <asp:ListItem Value="L">Liquidación</asp:ListItem>
                                <asp:ListItem Value="R">Enviar a Comsión</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-1">
                            <asp:Label ID="Label4" runat="server" Text="Monto Inicial:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtMontoInicial" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1_txtMontoInicial" FilterType="Custom, Numbers"
                                runat="server" TargetControlID="txtMontoInicial" ValidChars=".">
                            </asp:FilteredTextBoxExtender>
                        </div>
                        <div class="col-1">
                            <asp:Label ID="Label8" runat="server" Text="Monto Final:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtMontoMax" runat="server" OnTextChanged="txtMontoMax_TextChanged" CssClass="col-9 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNroSocio_FilteredTextBoxExtender" FilterType="Custom, Numbers"
                                runat="server" TargetControlID="txtMontoMax" ValidChars=".">
                            </asp:FilteredTextBoxExtender>
                        </div>
                        
                        <div style="display: none">
                            <asp:Label ID="lblGrdEstado" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblGrilla" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-center">
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                        </div>
                    </div>

                    <div>
                        <asp:GridView ID="grdAsignacion" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnSelectedIndexChanged="grdAsignacion_SelectedIndexChanged">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>

                                <asp:TemplateField HeaderText="ACCION" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAccionGRDASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Accion")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="DESCRIPCION" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="MONTO INICIAL" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoInicialGRDASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MONTO_INICIAL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="MONTO FINAL" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoCreditoGRDASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MONTO_CREDITO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar">
                                    <ControlStyle Font-Bold="True" ForeColor="#000099" />
                                    <HeaderStyle Width="50px" />
                                    <ItemStyle HorizontalAlign="Justify" />
                                </asp:CommandField>
                                <%-- <asp:CommandField ShowDeleteButton="True" DeleteText="Eliminar"
                                                    ShowHeader="True" EditImageUrl="~/icon/edit-undo.png" >
                                            <ItemStyle ForeColor="Red" />
                                            </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblMensaje" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
