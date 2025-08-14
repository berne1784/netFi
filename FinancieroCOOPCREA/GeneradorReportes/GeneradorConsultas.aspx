<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="GeneradorConsultas.aspx.cs" Inherits="_Default" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script src="../jquery/jquery.min.js"></script>

    <script languaje="javascript" type="text/javascript">

        function CancelarG() {
            document.getElementById('<%=ddlReportes.ClientID %>').value = "1";
            __doPostBack("<%= ddlReportes.UniqueID %>", "");
        }
        function Cancelar1() {
        }

        function Cancelar2() {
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

    <style type="text/css">
        .hiddenColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-8 flex flex-wrap">
                    <div class="col-5">

                        <!--GRUPO DE REPORTES-->
                        <div class="col-10 caja">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label7" runat="server" Text="Grupo de Reportes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:Panel ID="Panel10" runat="server" Height="150px" CssClass="tablaFija" ScrollBars="Vertical">
                                    <asp:GridView ID="grdGrupos" runat="server" AutoGenerateColumns="False" CssClass="table"
                                        OnSelectedIndexChanged="grdGrupos_SelectedIndexChanged" Width="100%"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                        <Columns>
                                            <asp:BoundField DataField="CODIGO_GRUPO" HeaderText="CODIGO">
                                                <HeaderStyle Height="10px" HorizontalAlign="Justify" Width="25px" />
                                                <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="NOMBRE_GRUPO" HeaderText="NOMBRES">
                                                <HeaderStyle HorizontalAlign="Justify" />
                                                <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>

                    <div class="col-5">

                        <!--LISTA DE REPORTES-->
                        <div class="col-10 caja">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label8" runat="server" Text="Lista de Reportes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="150px" CssClass="tablaFija">
                                    <asp:GridView ID="grdReportes" runat="server" AutoGenerateColumns="False" CssClass="table" EmptyDataText="El Grupo Seleccionado no Contiene Datos..."
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        OnSelectedIndexChanged="grdReportes_SelectedIndexChanged" Width="100%">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCodigoGrupo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_grupo")%> ' Visible="False"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="orden" HeaderText="ORDEN">
                                                <HeaderStyle HorizontalAlign="Justify" />
                                                <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="nombre_reporte" HeaderText="NOMBRE REPORTE">
                                                <HeaderStyle HorizontalAlign="Justify" />
                                                <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="consulta_sql" HeaderText="CONSULTA" Visible="false">
                                                <HeaderStyle HorizontalAlign="Justify" />
                                                <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="titulo_reporte" HeaderText="TITULO" Visible="false">
                                                <HeaderStyle HorizontalAlign="Justify" />
                                                <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="alterna" HeaderText="EJECUTA API" ItemStyle-CssClass="hiddenColumn" HeaderStyle-CssClass="hiddenColumn" />
                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>

                    <!--NOMBRE DEL REPORTE-->
                    <div class="col-10 caja flex flex-just-center">
                        <div class="col-7 flex flex-wrap flex-just-s-between flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="lblNomCon" runat="server" Text="Nombre Consulta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtNomConsulta" runat="server" ReadOnly="True" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-7 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Titulo Consulta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtTituloConsulta" runat="server" ReadOnly="True" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 caja flex flex-wrap">
                        <div class="col-3">
                            <asp:Panel ID="pnlAgregarControles" ScrollBars="Vertical" runat="server" CssClass="col-10" Height="200"></asp:Panel>
                        </div>
                        <div class="col-7">
                            <div class="col-10 txt-align-right">
                                <asp:CheckBox ID="chkVerConsulta" runat="server" AutoPostBack="True" OnCheckedChanged="chkVerConsulta_CheckedChanged" CssClass="txt-small" Text="Ver Consulta" />
                            </div>
                            <div>
                                <asp:TextBox ID="txtConsulta" runat="server" Height="195px" ReadOnly="True" CssClass="col-10" TextMode="MultiLine" Visible="False"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>

                <!--BOTONES CONTROL-->
                <div class="col-2">
                    <div class="col-10 caja txt-align-center">
                        <asp:Label ID="Label1" runat="server" Text="Reportes XML" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center"></asp:Label>
                        <asp:DropDownList ID="ddlReportes" runat="server" CssClass="col-10" AutoPostBack="True" OnSelectedIndexChanged="ddlReportes_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnReporContables" runat="server" OnClick="btnReporContables_Click" Text="Reportes Contables" CssClass="col-10" />
                        <asp:Label ID="lblDireccion" runat="server" Visible="False"></asp:Label>
                    </div>

                    <asp:Panel ID="pnlBotonesExportar" runat="server">

                        <div class="caja">
                            <asp:Label ID="lblTexto" runat="server" Text="Separador Para &lt;br&gt; Archivo Texto : "></asp:Label>
                            <asp:TextBox ID="txtSeparador" runat="server" Width="50px">|</asp:TextBox>
                        </div>

                        <div class="caja">
                            <asp:Button ID="btnExcel" runat="server" CssClass="col-10" OnClick="btnExcel_Click" Text="Exportar Excel" />
                        </div>

                        <div class="caja">
                            <asp:Button ID="btnXml" runat="server" CssClass="col-10" OnClick="btnXml_Click" Text="Exportar XML" />
                        </div>

                        <div class="caja">
                            <asp:Button ID="btnTexto" runat="server" CssClass="col-10" OnClick="btnTexto_Click" Text="Exportar Texto" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnArchivoPDF" runat="server" CssClass="col-10" OnClick="btnArchivoPDF_Click" Text="Exportar Archivo PDF" />
                        </div>

                    </asp:Panel>
                </div>
            </div>

            <div class="col-10" style="display: none">
                <asp:GridView ID="grdVariables" runat="server" AutoGenerateColumns="False" CssClass="mGrid" GridLines="Vertical" Height="128px" PageSize="5" Style="margin-left: 0px" TabIndex="2" Width="180px" Visible="False">
                    <AlternatingRowStyle BackColor="White" CssClass="filaAlterna" ForeColor="#284775" />
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:TextBox ID="txtCodVar" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo")%> ' Visible="false"></asp:TextBox>
                                <asp:TextBox ID="txtVariable" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "variable")%> ' Visible="false"></asp:TextBox>
                                <asp:TextBox ID="txtVarEtiqueta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "etiqueta")%> ' Visible="false"></asp:TextBox>
                                <asp:TextBox ID="txtVarTipoVar" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tipo_variable")%> ' Visible="false"></asp:TextBox>
                                <asp:TextBox ID="txtVarConsulta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "consulta")%> ' Visible="false"></asp:TextBox>
                            </ItemTemplate>
                            <HeaderStyle Height="10px" HorizontalAlign="Justify" Width="1px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="variable" HeaderText="VARIABLE">
                            <HeaderStyle Height="10px" HorizontalAlign="Justify" Width="25px" />
                            <ItemStyle HorizontalAlign="Justify" />
                        </asp:BoundField>
                    </Columns>
                    <HeaderStyle BackColor="#669999" CssClass="cabeceraTabla" />
                    <RowStyle BackColor="#CCCCCC" CssClass="fila" ForeColor="#333333" />
                    <SelectedRowStyle BackColor="Yellow" CssClass="filaSeleccionada" />
                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                </asp:GridView>
                <asp:Label ID="lblCodigo" runat="server" Visible="False"></asp:Label>

                <asp:Label ID="lblCodOrden" runat="server" Visible="False"></asp:Label>
                <br />
                <asp:Label ID="lblCodGrupo" runat="server" Visible="False"></asp:Label>
                <br />
                <asp:Label ID="lblActiva" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblRuta" runat="server"></asp:Label>
                <asp:Label ID="lblEjecutaApi" runat="server" Visible="False"></asp:Label>
            </div>

            <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelG" Drag="true" OkControlID="btnOkayG" OnCancelScript="CancelarG();"
                OnOkScript="NewExpanseOkayG();" PopupControlID="PanelG" TargetControlID="LinkButton5">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayG" value="Done" type="button" />
                <input id="btnCancelG" value="Cancel" type="button" />
            </div>

            <div id="PanelG" style="display: none;">
                <iframe id="Iframe5" runat="server" frameborder="0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnArchivoPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

