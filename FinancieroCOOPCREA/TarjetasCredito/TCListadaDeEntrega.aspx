<%@ Page Title="Entrega de Tarjetas de Créditos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCListadaDeEntrega.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function Cancelari() {

        }

        function download(data, filename, formato) {

            const base64ToArrayBuffer = (base64) => {
                const binaryString = window.atob(base64);
                const binaryLen = binaryString.length;
                const bytes = new Uint8Array(binaryLen);
                for (let i = 0; i < binaryLen; i++) {
                    const ascii = binaryString.charCodeAt(i);
                    bytes[i] = ascii;
                }
                return bytes;
            };

            const saveByteArray = (fileName, byte) => {
                const blob = new Blob([byte], { type: "application/" + formato });
                const link = document.createElement("a");
                link.href = window.URL.createObjectURL(blob);
                link.download = fileName;
                link.click();
            };

            const sampleArr = base64ToArrayBuffer(data);
            saveByteArray(filename, sampleArr);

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
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalle();
        }

        //************************************************************************************
        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Entrega de Tarjetas de Crédito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                <div class="col-4 caja flex-align-items-center">
                    <asp:Label ID="Label4" runat="server" Text="Buscar por:"></asp:Label>
                    <asp:DropDownList ID="ddlBusqueda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlBusqueda_SelectedIndexChanged">
                        <asp:ListItem Value="NO"> Nombre </asp:ListItem>
                        <asp:ListItem Value="CE"> Cédula </asp:ListItem>
                        <asp:ListItem Value="CO"> Código </asp:ListItem>
                        <asp:ListItem Selected="True" Value="TO"> Todos </asp:ListItem>
                        <asp:ListItem Value="SU"> Sucursal </asp:ListItem>
                    </asp:DropDownList>
                    <asp:TextBox ID="txtNombre" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtCedula" runat="server" Visible="false"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="txtValorAvance_FilteredTextBoxExtender" runat="server" TargetControlID="txtCedula" FilterType="Numbers"></asp:FilteredTextBoxExtender>
                    <asp:TextBox ID="txtCodigo" runat="server" Visible="false"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCodigo" FilterType="Numbers"></asp:FilteredTextBoxExtender>
                    <asp:DropDownList ID="ddlSucursal" runat="server" AutoPostBack="True" CssClass="col-big input-form">
                    </asp:DropDownList>
                    <div class="col-4 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <div style="display: none">
                    <asp:Label ID="lblURL" runat="server"></asp:Label>
                    <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                    <asp:Label ID="lblContrasena" runat="server"></asp:Label>

                    <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                    <asp:Label ID="lblNumeroSolicitud" runat="server"></asp:Label>
                    <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                    <asp:Label ID="lblTipoSolicitud" runat="server"></asp:Label>
                </div>
                <div class="col-10 caja">
                    <div id="divDetalle" onscroll="saveScrollPosDetalle();" class="col-10 tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdDatos" runat="server" Width="100%"
                            CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            AutoGenerateColumns="False" OnRowCommand="grdDatos_RowCommand" EmptyDataText="No hay tarjetas de crédito por entregar...">
                            <Columns>
                                <asp:TemplateField HeaderText="Nro de tarjeta" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSolicitudGRD" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nro de tarjeta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroTarjetaGRD" runat="server" Text='<%# Eval("ID_NUMERO_TARJETA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSocioGRD" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRD" Text='<%# Bind ("NOMBRES") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod de Agencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodAgenciaGRD" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Agencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAgenciaGRD" Text='<%# Bind ("DESCRIPCION_SUCURSAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cupo Aprobado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDEscripcionSucursalGRD" Text='<%# Bind ("CUPO_APROBADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Lugar de Entrega">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodMonedaGRD" Text='<%# Bind ("DIRECCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado de plastico">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRD" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Numero cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCuentaGRD" Text='<%# Bind ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Email" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmailGRD" Text='<%# Bind ("EMAIL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="entregarGRD" runat="server" Text="Entregar" CommandName="entregar" CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    
                    <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top:5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                        </div>
                    </div>
                    <div class="col-10" style="display: none">
                        <asp:CheckBox ID="chkMarcarTodo" Style="margin: 3px; margin-bottom: -8px;" runat="server" Text="Seleccionar/Deseleccionar Todo" OnCheckedChanged="chkMarcarTodo_CheckedChanged" AutoPostBack="True" />

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnEntregar" runat="server" Text="Entregar" CssClass="col-10" OnClick="btnEntregar_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnCancelar" CssClass="col-10" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnEntregar" />
            <asp:PostBackTrigger ControlID="grdDatos" />
            <asp:PostBackTrigger ControlID="btnImprimir"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

