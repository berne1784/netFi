<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="DetalleRubrosRolPopup.aspx.cs" Inherits="ListadoEmpleadoPopUp" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%--<script language="javascript" src="../Compras/jquery/jquery-1.8.2.js" type="text/javascript"></script>--%>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="modal-container">
                <div class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>Detalle Rubros Rol
                        </h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-2 caja">
                            <div class="col-10 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                            </div>
                        </div>
                        <div class="col-8 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-2">
                                    <asp:Label ID="Label2" runat="server" Text="Valor:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtValor" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Observacion:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtObservacion" runat="server" CssClass="col-10" TextMode="MultiLine" Rows="3"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label3" runat="server" Text="Fecha:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <cc1:DatePicker ID="txtFecha" Width="85px" runat="server" />
                                </div>
                            </div>

                            <div style="display: none">
                                <asp:Label ID="lblCodIngre" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodFila" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="lblObservaciones" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="lblVal" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="lblFec" runat="server" Visible="False"></asp:Label>
                                <br />
                                <asp:Label ID="lblEmpresa" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="lblEmpleado" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="lblTipoEmpleado" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="lblRol" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="lblRubCod" runat="server" Text="" Visible="false"></asp:Label>
                                <asp:Label ID="lblDate" runat="server" Text="" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" Height="280px" ScrollBars="Vertical" CssClass="tablaFija">
                            <asp:GridView ID="grdDetalle" Width="100%" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdDetalle_RowCommand">
                                <Columns>

                                    <asp:TemplateField HeaderText="Cod. Ingreso">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodIng" Text='<%# Eval("codigo_ingreso") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Fila">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodFila" Text='<%# Eval("codigo_fila") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="T. Rol">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoRol" Text='<%# Eval("tipo_rol") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Rub">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodRub" Text='<%# Eval("rub_codigo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Empl">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodEmp" runat="server" Text='<%# Eval("codigo_empleado") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombre" Text='<%# Eval("nombres") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecha" Text='<%# Convert.ToDateTime(Eval("fecha")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValor" Text='<%# Eval("valor") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObs" Text='<%# Eval("observaciones") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="editar" Text="editar" />
                                    <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                        <ControlStyle ForeColor="Red" />
                                        <HeaderStyle ForeColor="Red" />
                                    </asp:ButtonField>

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
