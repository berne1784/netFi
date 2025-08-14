<%@ Page Language="C#" Title="" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="NomHorasExtrasSuplemetarias.aspx.cs" Inherits="Nomina_NomHorasExtrasSuplemetarias" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodEmp.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodEmp.UniqueID %>", "");
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblNumeroSolicitud" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblCodigoEmpleado" runat="server" Visible="false"></asp:Label>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBoxEliminacion" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/> 
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Ingreso de Horas Extraordinarias y Suplementarias" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label22" runat="server" Text="Empleado: " Style="margin-right: 5px;"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodEmp" runat="server" AutoPostBack="True" OnTextChanged="txtCodEmp_TextChanged" CssClass="col-2 txt-align-right" ToolTip="Buscar Por Codigo"></asp:TextBox>
                            <asp:TextBox ID="txtNombreEmpleado" runat="server" Enabled="False" Font-Bold="True" ReadOnly="True" ForeColor="#012840" CssClass="col-7"></asp:TextBox>
                            <asp:Button ID="btnBuscarEmpleado" runat="server" Text="..." OnClick="btnBuscarEmpleado_Click" />
                            <input id="Hiddeni" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Horas Extraordinaria:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtHorasExtraordinarias" CssClass="col-2 txt-align-right" runat="server">0</asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtHorasExtraordinarias"
                                                FilterType="Custom, Numbers" runat="server" ValidChars="." BehaviorID="_content_FilteredTextBoxExtender3"></asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Horas Suplementarias:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtHorasSuplementarias" CssClass="col-2 txt-align-right" runat="server" >0</asp:TextBox>
                             <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtHorasSuplementarias"
                                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender2"></asp:FilteredTextBoxExtender>
                        </div>
                    </div> 

                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Horas Nocturnas:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtHorasNocturnas" CssClass="col-2 txt-align-right" runat="server">0</asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtHorasNocturnas"
                                                FilterType="Custom, Numbers" runat="server" ValidChars="." BehaviorID="_content_FilteredTextBoxExtender1"></asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                        <div style="display: none">
                            <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                            <input id="sNumeroRegistro" type="hidden" />
                            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
                        </div>

                        <div style="display: none">
                            <asp:Label ID="lblNewDetalle" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroSecuencia" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroSecuenciaAUX" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoEmpleadorLider" runat="server"></asp:Label>
                            <asp:Label ID="lblFechaSistema" runat="server"></asp:Label>
                        </div>
                    </div>

                 
                </div>

                <div class="col-5"> 
                     <div class="col-10" style="margin-top: 5px">

                         <asp:Label ID="Label7" runat="server" Text="REGISTROS GUARDADOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                         <asp:GridView ID="grdPersonalIngresados" runat="server" AutoGenerateColumns="false" CssClass="table"
                             HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No se ha encontrado ningun registro." OnRowCommand="grdPersonalIngresados_RowCommand">
                             <Columns>
                             <asp:TemplateField HeaderText="N.Solicitud" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroSolicitudGRD" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="Cod.Empledo">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoEmpleadoGRD" runat="server" Text='<%# Eval("CODEMP") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="Nombres.Empledo">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombresEmpleadoGRD" runat="server" Text='<%# Eval("NOMBRES") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Num.Horas.Extra">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumHorasExtraGRD" runat="server" Enabled="false" Text='<%# Eval("NUMERO_HORAS_EXTRAORDINARIA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Num.Horas.Sup">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumHorasSupleGRD" runat="server" Enabled="false" Text='<%# Eval("NUMERO_HORAS_SUPLEMENTARIAS") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Num.Horas.Noc">
                                <ItemTemplate>
                                    <asp:Label ID="lblHorasNocturnasGRD" runat="server" Text='<%# Eval("NUMERO_HORAS_NOCTURNAS") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                             <asp:ButtonField CommandName="Eliminar" Text="Eliminar" />
                        </Columns>
                    </asp:GridView>
                    </div>
                   
                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="200px"> 
                             <asp:Label ID="Label6" runat="server" Text="REGISTROS AGREGADOS PARA GUARDAR" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:GridView ID="grdPersonal" runat="server" AutoGenerateColumns="false" CssClass="table" OnRowDataBound="grdPersonal_RowDataBound" OnRowCommand="grdPersonal_RowCommand"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No se ha encontrado ningun registro.">
                                <Columns>
                                    <asp:TemplateField HeaderText="Num. Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumSolicitudGRD" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Hora Sis">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaSistemaGRD" runat="server" Text='<%# Eval("MCLI_FECHA_HORA_SIS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Emp.Lider">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmpleadoLiderGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO_LIDER") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Empledo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmpleadoGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Num.Horas.Extra">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumHorasExtraGRD" runat="server" Enabled="false" Text='<%# Eval("NUMERO_HORAS_EXTRAORDINARIA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Num.Horas.Sup">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumHorasSupleGRD" runat="server" Enabled="false" Text='<%# Eval("NUMERO_HORAS_SUPLEMENTARIAS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Num.Horas.Nocturnas">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumHorasNocGRD" runat="server" Enabled="false" Text='<%# Eval("NUMERO_HORAS_NOCTURNAS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# Eval("SOLICITUD_OBSERVACIONES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div> 
                   
                </div>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;" scrolling="auto"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
