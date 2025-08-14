<%@ Page Title="Revision Tecnica de Tarjetas de Créditos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCListaRevisionTecnica.aspx.cs" Inherits="Default3" %>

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

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Revisión Técnica de Tarjetas de Crédito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">

                <div class="col-10 caja">
                    <asp:GridView ID="grdDatos" runat="server" Width="100%"
                        CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        AutoGenerateColumns="False" OnRowCommand="grdDatos_RowCommand" EmptyDataText="No hay tarjetas de crédito por revisar...">
                        <Columns>
                            <asp:TemplateField HeaderText="Nro de Solicitud" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSolicitudGRD" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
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

                            <asp:TemplateField HeaderText="Cupo Solicitado">
                                <ItemTemplate>
                                    <asp:Label ID="lblDEscripcionSucursalGRD" Text='<%# Bind ("CUPO_SOLICITADO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Marcar">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkMarcarGRD" Style="margin: 3px; margin-bottom: -8px;" runat="server" Text="" Checked='<%# Bind ("check") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField>
                                <ItemTemplate>
                                   <asp:LinkButton ID="entregarGRD" runat="server" Text="Revisión"  CommandName="entregar" CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>'/>
                                    </ItemTemplate>
                             </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <asp:CheckBox ID="chkMarcarTodo" Style="margin: 3px; margin-bottom: -8px;" runat="server" Text="Seleccionar/Deseleccionar Todo" OnCheckedChanged="chkMarcarTodo_CheckedChanged" AutoPostBack="True"/>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnEntregar" runat="server" Text="Revisión" CssClass="col-10" OnClick="btnEntregar_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnEntregar" />
            <asp:PostBackTrigger ControlID="grdDatos" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

