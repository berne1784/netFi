<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ProcesosContaOtorgamiento.aspx.cs" Inherits="configuraciones_ProcesosContaOtorgamiento" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <table width="100%">
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td valign="top">
                        <table width="100%">
                            <tr>
                                <td>

                                    <asp:Label ID="Label7" runat="server" Text="Moneda: "></asp:Label>

                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodMoneda" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                                    <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged" Width="150px"></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label2" runat="server" Text="Cod. Grupo: "></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodGrupo" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                                    <asp:DropDownList ID="ddlCodGrupo" runat="server" OnSelectedIndexChanged="ddlCodGrupo_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Cod. Proceso: "></asp:Label>

                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodProcesoContable" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                                    <asp:DropDownList ID="ddlDescProcContable" runat="server" AutoPostBack="True" Width="300px" OnSelectedIndexChanged="ddlDescProcContable_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text="Cod. Transa: "></asp:Label>
                                </td>
                                <td>

                                    <asp:TextBox ID="txtCodTransa" runat="server" Width="50px"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label4" runat="server" Text="Observaciones: "></asp:Label>
                                </td>
                                <td>

                                    <asp:TextBox ID="txtObservaciones" runat="server" Height="60px" TextMode="MultiLine" Width="300px"></asp:TextBox>

                                </td>
                            </tr>
                        </table>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <asp:ImageButton ID="imgbtnNuevo" runat="server" ImageUrl="~/icon/new.png" OnClick="imgbtnNuevo_Click" Width="50px" />
                                    <br />
                                    <asp:Label ID="Label5" runat="server" Text="Nuevo"></asp:Label>
                                </td>
                                <td align="center">
                                    <asp:ImageButton ID="imgbtnGrabar" runat="server" Width="50px" ImageUrl="~/icon/Save.png" OnClick="imgbtnGrabar_Click" />
                                    <br />
                                    <asp:Label ID="Label6" runat="server" Text="Grabar"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <fieldset style="width: 670px">
                            <legend class="etiquetaCabeceraFormulario">Listado Proc. Otor. de Credito</legend>
                            <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                                <asp:GridView ID="grdListaProConOtor" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnRowCommand="grdListaProConOtor_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="C.G.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodGrupoGRDPROCONOTOR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_GRUPO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Segmento">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSegmentoGRDPROCONOTOR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SEGMENTO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Pro.Conta.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodProContaGRDPROCONOTOR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PROC_CONTABLE") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Proceso">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProcesoGRDPROCONOTOR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROCESO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Transa.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodTransaGRDPROCONOTOR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObsGRDPROCONOTOR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                            <ItemStyle ForeColor="Red" />
                                        </asp:ButtonField>

                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </fieldset>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <fieldset style="width: 1108px">
                            <legend class="etiquetaCabeceraFormulario">Detalle Contabilización de Proceso Contable</legend>
                            <asp:Panel ID="Panel2" runat="server" Height="160px" ScrollBars="Vertical">
                                <asp:GridView ID="grdDetProCont" runat="server" AutoGenerateColumns="False" CssClass="mGrid" Width="100%" EmptyDataText="No hay datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Reingreso">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReingreso" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_REINGRESO") %>'></asp:Label>
                                            </ItemTemplate>
                                            <%--<HeaderStyle Width="70px" />--%></asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cód. Tipo Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodTipoCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIP_CUE_CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                            <%--<HeaderStyle Width="170px" />--%></asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cód. Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                            <%--<HeaderStyle Width="100px" />--%></asp:TemplateField>
                                        <asp:TemplateField HeaderText="Concepto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConceptoDet" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_CONCEPTO") %>'></asp:Label>
                                            </ItemTemplate>
                                            <%--<HeaderStyle Width="300px" />--%></asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cred. Deb.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCredDeb" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_CRE_DEB") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--<asp:TemplateField HeaderText="COM_COMPROMISO" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComCompromiso" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_COMPROMISO") %>'></asp:Label>
                                                </ItemTemplate>
                                           </asp:TemplateField>--%>

                                        <%--<asp:TemplateField HeaderText="COM_DEVEN_GA" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComDevenga" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_DEVEN_GA") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                        <%--<asp:TemplateField HeaderText="COM_DEVEN_IN" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComDevenIn" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_DEVEN_IN") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Num. Linea">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumLinea" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_LINEA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CODIGO_EMPRESA" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoEmp" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CODIGO_PROC_CONTABLE" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProcCont" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PROC_CONTABLE") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CODIGO_MONEDA" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMoneda" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--<asp:TemplateField HeaderText="PER_CODIGO" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoPeriodo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PER_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Rango Dias Ini.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasIni" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"RANGO_DIAS_INI") %>'></asp:Label>
                                            </ItemTemplate>
                                            <%-- <HeaderStyle Width="150px" />--%></asp:TemplateField>
                                        <asp:TemplateField HeaderText="Rango Dias Fin.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasFin" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"RANGO_DIAS_FIN") %>'></asp:Label>
                                            </ItemTemplate>
                                            <%--<HeaderStyle Width="150px" />--%></asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cód. Campo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodCampo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAMPO") %>'></asp:Label>
                                            </ItemTemplate>
                                            <%--<HeaderStyle Width="100px" />--%></asp:TemplateField>
                                        <%--<asp:ButtonField CommandName="eliminar" Text="Eliminar" >
                                            <ItemStyle ForeColor="Red" />
                                            </asp:ButtonField>--%>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
