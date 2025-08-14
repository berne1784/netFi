<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupDetalleSolicitudCompra.aspx.cs" Inherits="ActivosFijos_PopupDetalleSolicitusCompra" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function cancel() {
            window.parent.document.getElementById('btnCancelDET').click();
        }

        function CalcularItems() {
            __doPostBack("<%= btnCalcularItems.UniqueID %>", "");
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

        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalle();
        }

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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-10">
                <div class="modal-header">
                    <div>
                        <h2>Detalle Solicitud de Compra</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-2 caja" style="display:none">
                            <div class="col-10 flex flex-wrap flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                
                            </div>

                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label48" runat="server" Text="Prioridad" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10" style="margin-top: 5px">
                                <asp:DropDownList ID="ddlPrioridades" AutoPostBack="true" CssClass="col-10" OnSelectedIndexChanged="ddlPrioridades_SelectedIndexChanged" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <asp:Label ID="Label1" runat="server" Font-Bold="true" CssClass="txt-medium" Text="Solicitud Número: "></asp:Label>
                            <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>

                            <div style="display: none">
                                <asp:Label ID="lblCodigoDocumento" runat="server"></asp:Label>
                                <asp:Label ID="lblNumeroRegGRD" runat="server"></asp:Label>
                            </div>
                            <div style="display:none">
                                <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                                <input id="sNumeroRegistro" type="hidden" />
                                <asp:Button ID="Button1" runat="server" Text="Button" style="display:none" />
                            </div>
                        </div>
                        <div style="display:none">
                            <asp:Button ID="btnCalcularItems" runat="server" Text="Button" style="display:none" OnClick="btnCalcularItems_Click" />
                        </div>
                        <div class="col-10 caja">
                            <div id="divDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                <asp:GridView ID="grDetalleSolicitud" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existe detalle..."
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowDataBound="grDetalleSolicitud_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelec" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelec_CheckedChanged" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="#" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroFilaGRDDETGRUPOR" Text='<%# Container.DataItemIndex + 1%>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ESTADOS">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlEstadosGRDDETSOLI" AppendDataBoundItems="true" runat="server" OnSelectedIndexChanged="ddlEstadosGRDDETSOLI_SelectedIndexChanged" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PROCESO" Visible="true">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlProcesosGRDDETSOLI" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProcesosGRDDETSOLI_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Departamento" Visible="false">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDepartamentoGRDDETSOLI" runat="server" CssClass="col-10" AutoPostBack="True" OnSelectedIndexChanged="ddlDepartamentoGRDDETSOLI_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario Destino" Visible="false">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlUsuarioDestionoGRDDETSOLI" CssClass="col-10" Enabled="false" runat="server" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Entregar">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEntregarGRDDETSOLI" Enabled="false" CssClass="col-6 txt-align-right" onBlur="CalcularItems()" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtEntregarGRDDETSOLI_FilteredTextBoxExtender" runat="server" TargetControlID="txtEntregarGRDDETSOLI" FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Realizar Compra">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRealizarCompraGRDDETSOLI" Enabled="false" CssClass="col-6 txt-align-right" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtRealizarCompraGRDDETSOLI_FilteredTextBoxExtender" runat="server" TargetControlID="txtRealizarCompraGRDDETSOLI" FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Obs">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionesGRDDETSOLI" Enabled="false" runat="server" TextMode="MultiLine" Height="50px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Ingreso">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaIngresoGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Departamento">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoDepartamentoGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionDepartamentoGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO_DESTINO")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionUsuarioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bienes">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoBienServicioGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_CODIGO")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionBienServicioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cantidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCantidadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Prioridad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPrioridadGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRIORIDAD")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionPrioridadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_PRIORIDAD")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tiempo Prioridad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTiempoPrioridadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIEMPO_PRIORIDAD")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIdGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center">
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
