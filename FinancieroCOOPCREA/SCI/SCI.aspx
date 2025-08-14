<%@ Page Language="C#" Title="Sistema de Cobros Interbancarios" EnableEventValidation="false" AutoEventWireup="true" CodeFile="SCI.aspx.cs" Inherits="SCI_SCI" MasterPageFile="~/principal.master" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDatosSCI2();
        }

        function saveScrollPosDatosSCI2() {
            try {
                document.getElementById("<%=scrollPosDatosSCI2.ClientID%>").value = document.getElementById("divScrollDatosSCI2").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatosSCI2() {
            try {
                document.getElementById("divScrollDatosSCI2").scrollTop = document.getElementById("<%=scrollPosDatosSCI2.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDatosSCI2" name="scrollPosDatosSCI2" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 caja flex flex-just-center">
                <asp:Label ID="Label5" runat="server" Text="SISTEMA DE COBROS INTERBANCARIOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Buscar SCI por secuencia" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Secuencia Nro. :" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblSecuencia" runat="server" Text="" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:TextBox ID="txtSecuencia" runat="server" CssClass="col-9" placeholder="Ej: 3279" BackColor="#FFFF66"></asp:TextBox>
                        </div>
                        <div class="col-2">
                            <asp:Button ID="btnBuscarSec" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscarSec_Click" />
                        </div>

                        <div class="col-5">
                            <asp:Label ID="lblMensaje" runat="server" Text="" Font-Size="14px" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label156" runat="server" Text="SCI 2" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:Label ID="Label2" runat="server" Text="1" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label1" runat="server" Text="Ruta archivo SCI 2:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:FileUpload ID="fullArchivo" CssClass="col-9" runat="server" BackColor="#FFFF66" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-4 caja">
                            <asp:Button ID="btnImportarSCI2" Text="Importar SCI2" CssClass="col-10" runat="server" OnClick="btnImportarSCI2_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label389" runat="server" Text="SCI 3" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:Label ID="Label3" runat="server" Text="2" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-4 caja">
                            <asp:Button ID="btnGenerarSCI3" Text="Generar SCI3" runat="server" CssClass="col-10" OnClick="btnGenerarSCI3_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 caja">
                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                    <asp:Label ID="Label7" runat="server" Text="Datos importados SCI 2" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>

                <div id="divScrollDatosSCI2" onscroll="saveScrollPosDatosSCI2();" class="tablaFija" style="height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                    <asp:GridView ID="grdDatosImportSCI2" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay datos cargados.">
                        <Columns>
                            <asp:TemplateField HeaderText="Fecha">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaGRDDatosImportSCI2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fechor_ifi_cobradora") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Valor">
                                <ItemTemplate>
                                    <asp:Label ID="lblValorGRDDatosImportSCI2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"monto_transferido") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cobra">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodGrdDetalle" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_cliente_cobrador") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Paga">
                                <ItemTemplate>
                                    <asp:Label ID="lblPagaGRDDatosImportSCI2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_cliente_pagador") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cta. Paga">
                                <ItemTemplate>
                                    <asp:Label ID="lblCtaPagaGRDDatosImportSCI2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cuen_numero_cuenta") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ID. Paga">
                                <ItemTemplate>
                                    <asp:Label ID="lblIDPagaGRDDatosImportSCI2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cedula_cliente_pagador") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="DEB">
                                <ItemTemplate>
                                    <asp:Label ID="lblDebitadoGRDDatosImportSCI2" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"debitado") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Mensaje">
                                <ItemTemplate>
                                    <asp:TextBox ID="lblCodEstadoGRDDatosImportSCI2" runat="server" ReadOnly="true" BackColor="#FFFF66" Width="30px" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_estado") %>'></asp:TextBox>
                                    <asp:TextBox ID="lblEstadoGRDDatosImportSCI2" runat="server" ReadOnly="true" Width="100px" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_estado") %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImportarSCI2" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
