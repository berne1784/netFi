<%@ Page Language="C#" Title="Parametrización Débito Automático" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCParametrizacionDebitoAutomatico.aspx.cs" Inherits="TarjetasCredito_TCParametrizacionDebitoAutomatico" UICulture="es" Culture="es-MX" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(mensaje) {
            alert(mensaje);
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" EnableScriptGlobalization='True' EnableScriptLocalization='True' runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div style="display: none">
                <asp:Label ID="lblURL" runat="server"></asp:Label>
                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                <asp:Label ID="lblContrasena" runat="server"></asp:Label>
                <asp:Label ID="lblCedula" runat="server"></asp:Label>
            </div>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Batch Débito Automático" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>
            <div class="col-12 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label39" runat="server" Text="Mantenimiento Ejecución Batch" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Nombre Batch:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlConfBatch" CssClass="col-5" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlConfBatch_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="0">Seleccione...</asp:ListItem>
                                    <asp:ListItem Value="1">Cobros automáticos mora</asp:ListItem>
                                    <asp:ListItem Value="2">Cobros automáticos</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Hora Corte:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlHora" CssClass="col-2" AutoPostBack="true" runat="server">
                                    <asp:ListItem Selected="True" Value="-1">Hora</asp:ListItem>
                                    <asp:ListItem Value="00">00</asp:ListItem>
                                    <asp:ListItem Value="01">01</asp:ListItem>
                                    <asp:ListItem Value="02">02</asp:ListItem>
                                    <asp:ListItem Value="03">03</asp:ListItem>
                                    <asp:ListItem Value="04">04</asp:ListItem>
                                    <asp:ListItem Value="05">05</asp:ListItem>
                                    <asp:ListItem Value="06">06</asp:ListItem>
                                    <asp:ListItem Value="07">07</asp:ListItem>
                                    <asp:ListItem Value="08">08</asp:ListItem>
                                    <asp:ListItem Value="09">09</asp:ListItem>
                                    <asp:ListItem Value="10">10</asp:ListItem>
                                    <asp:ListItem Value="11">11</asp:ListItem>
                                    <asp:ListItem Value="12">12</asp:ListItem>
                                    <asp:ListItem Value="13">13</asp:ListItem>
                                    <asp:ListItem Value="14">14</asp:ListItem>
                                    <asp:ListItem Value="15">15</asp:ListItem>
                                    <asp:ListItem Value="16">16</asp:ListItem>
                                    <asp:ListItem Value="17">17</asp:ListItem>
                                    <asp:ListItem Value="18">18</asp:ListItem>
                                    <asp:ListItem Value="19">19</asp:ListItem>
                                    <asp:ListItem Value="20">20</asp:ListItem>
                                    <asp:ListItem Value="21">21</asp:ListItem>
                                    <asp:ListItem Value="22">22</asp:ListItem>
                                    <asp:ListItem Value="23">23</asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList ID="ddlMinutos" CssClass="col-2" AutoPostBack="true" runat="server">
                                    <asp:ListItem Selected="True" Value="-1">Minutos</asp:ListItem>
                                    <asp:ListItem Value="00">00</asp:ListItem>
                                    <asp:ListItem Value="01">01</asp:ListItem>
                                    <asp:ListItem Value="02">02</asp:ListItem>
                                    <asp:ListItem Value="03">03</asp:ListItem>
                                    <asp:ListItem Value="04">04</asp:ListItem>
                                    <asp:ListItem Value="05">05</asp:ListItem>
                                    <asp:ListItem Value="06">06</asp:ListItem>
                                    <asp:ListItem Value="07">07</asp:ListItem>
                                    <asp:ListItem Value="08">08</asp:ListItem>
                                    <asp:ListItem Value="09">09</asp:ListItem>
                                    <asp:ListItem Value="10">10</asp:ListItem>
                                    <asp:ListItem Value="11">11</asp:ListItem>
                                    <asp:ListItem Value="12">12</asp:ListItem>
                                    <asp:ListItem Value="13">13</asp:ListItem>
                                    <asp:ListItem Value="14">14</asp:ListItem>
                                    <asp:ListItem Value="15">15</asp:ListItem>
                                    <asp:ListItem Value="16">16</asp:ListItem>
                                    <asp:ListItem Value="17">17</asp:ListItem>
                                    <asp:ListItem Value="18">18</asp:ListItem>
                                    <asp:ListItem Value="19">19</asp:ListItem>
                                    <asp:ListItem Value="20">20</asp:ListItem>
                                    <asp:ListItem Value="21">21</asp:ListItem>
                                    <asp:ListItem Value="22">22</asp:ListItem>
                                    <asp:ListItem Value="23">23</asp:ListItem>
                                    <asp:ListItem Value="24">24</asp:ListItem>
                                    <asp:ListItem Value="25">25</asp:ListItem>
                                    <asp:ListItem Value="26">26</asp:ListItem>
                                    <asp:ListItem Value="27">27</asp:ListItem>
                                    <asp:ListItem Value="28">28</asp:ListItem>
                                    <asp:ListItem Value="29">29</asp:ListItem>
                                    <asp:ListItem Value="30">30</asp:ListItem>
                                    <asp:ListItem Value="31">31</asp:ListItem>
                                    <asp:ListItem Value="32">32</asp:ListItem>
                                    <asp:ListItem Value="33">33</asp:ListItem>
                                    <asp:ListItem Value="34">34</asp:ListItem>
                                    <asp:ListItem Value="35">35</asp:ListItem>
                                    <asp:ListItem Value="36">36</asp:ListItem>
                                    <asp:ListItem Value="37">37</asp:ListItem>
                                    <asp:ListItem Value="38">38</asp:ListItem>
                                    <asp:ListItem Value="39">39</asp:ListItem>
                                    <asp:ListItem Value="40">40</asp:ListItem>
                                    <asp:ListItem Value="41">41</asp:ListItem>
                                    <asp:ListItem Value="42">42</asp:ListItem>
                                    <asp:ListItem Value="43">43</asp:ListItem>
                                    <asp:ListItem Value="44">44</asp:ListItem>
                                    <asp:ListItem Value="45">45</asp:ListItem>
                                    <asp:ListItem Value="46">46</asp:ListItem>
                                    <asp:ListItem Value="47">47</asp:ListItem>
                                    <asp:ListItem Value="48">48</asp:ListItem>
                                    <asp:ListItem Value="49">49</asp:ListItem>
                                    <asp:ListItem Value="50">50</asp:ListItem>
                                    <asp:ListItem Value="51">51</asp:ListItem>
                                    <asp:ListItem Value="52">52</asp:ListItem>
                                    <asp:ListItem Value="53">53</asp:ListItem>
                                    <asp:ListItem Value="54">54</asp:ListItem>
                                    <asp:ListItem Value="55">55</asp:ListItem>
                                    <asp:ListItem Value="56">56</asp:ListItem>
                                    <asp:ListItem Value="57">57</asp:ListItem>
                                    <asp:ListItem Value="58">58</asp:ListItem>
                                    <asp:ListItem Value="59">59</asp:ListItem>
                                </asp:DropDownList>

                                <div style="display: none">
                                    <asp:DropDownList ID="ddlSegundos" CssClass="col-2" AutoPostBack="true" runat="server">
                                        <asp:ListItem Selected="True" Value="-1">Segundos</asp:ListItem>
                                        <asp:ListItem Value="00">00</asp:ListItem>
                                        <asp:ListItem Value="01">01</asp:ListItem>
                                        <asp:ListItem Value="02">02</asp:ListItem>
                                        <asp:ListItem Value="03">03</asp:ListItem>
                                        <asp:ListItem Value="04">04</asp:ListItem>
                                        <asp:ListItem Value="05">05</asp:ListItem>
                                        <asp:ListItem Value="06">06</asp:ListItem>
                                        <asp:ListItem Value="07">07</asp:ListItem>
                                        <asp:ListItem Value="08">08</asp:ListItem>
                                        <asp:ListItem Value="09">09</asp:ListItem>
                                        <asp:ListItem Value="10">10</asp:ListItem>
                                        <asp:ListItem Value="11">11</asp:ListItem>
                                        <asp:ListItem Value="12">12</asp:ListItem>
                                        <asp:ListItem Value="13">13</asp:ListItem>
                                        <asp:ListItem Value="14">14</asp:ListItem>
                                        <asp:ListItem Value="15">15</asp:ListItem>
                                        <asp:ListItem Value="16">16</asp:ListItem>
                                        <asp:ListItem Value="17">17</asp:ListItem>
                                        <asp:ListItem Value="18">18</asp:ListItem>
                                        <asp:ListItem Value="19">19</asp:ListItem>
                                        <asp:ListItem Value="20">20</asp:ListItem>
                                        <asp:ListItem Value="21">21</asp:ListItem>
                                        <asp:ListItem Value="22">22</asp:ListItem>
                                        <asp:ListItem Value="23">23</asp:ListItem>
                                        <asp:ListItem Value="24">24</asp:ListItem>
                                        <asp:ListItem Value="25">25</asp:ListItem>
                                        <asp:ListItem Value="26">26</asp:ListItem>
                                        <asp:ListItem Value="27">27</asp:ListItem>
                                        <asp:ListItem Value="28">28</asp:ListItem>
                                        <asp:ListItem Value="29">29</asp:ListItem>
                                        <asp:ListItem Value="30">30</asp:ListItem>
                                        <asp:ListItem Value="31">31</asp:ListItem>
                                        <asp:ListItem Value="32">32</asp:ListItem>
                                        <asp:ListItem Value="33">33</asp:ListItem>
                                        <asp:ListItem Value="34">34</asp:ListItem>
                                        <asp:ListItem Value="35">35</asp:ListItem>
                                        <asp:ListItem Value="36">36</asp:ListItem>
                                        <asp:ListItem Value="37">37</asp:ListItem>
                                        <asp:ListItem Value="38">38</asp:ListItem>
                                        <asp:ListItem Value="39">39</asp:ListItem>
                                        <asp:ListItem Value="40">40</asp:ListItem>
                                        <asp:ListItem Value="41">41</asp:ListItem>
                                        <asp:ListItem Value="42">42</asp:ListItem>
                                        <asp:ListItem Value="43">43</asp:ListItem>
                                        <asp:ListItem Value="44">44</asp:ListItem>
                                        <asp:ListItem Value="45">45</asp:ListItem>
                                        <asp:ListItem Value="46">46</asp:ListItem>
                                        <asp:ListItem Value="47">47</asp:ListItem>
                                        <asp:ListItem Value="48">48</asp:ListItem>
                                        <asp:ListItem Value="49">49</asp:ListItem>
                                        <asp:ListItem Value="50">50</asp:ListItem>
                                        <asp:ListItem Value="51">51</asp:ListItem>
                                        <asp:ListItem Value="52">52</asp:ListItem>
                                        <asp:ListItem Value="53">53</asp:ListItem>
                                        <asp:ListItem Value="54">54</asp:ListItem>
                                        <asp:ListItem Value="55">55</asp:ListItem>
                                        <asp:ListItem Value="56">56</asp:ListItem>
                                        <asp:ListItem Value="57">57</asp:ListItem>
                                        <asp:ListItem Value="58">58</asp:ListItem>
                                        <asp:ListItem Value="59">59</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />

                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnAgregar_Click" />
                            </div>
                        </div>

                        <asp:Panel ID="pnlListaHorasCorteBatch" ScrollBars="Vertical" Height="150px" runat="server" Style="margin-top: 5px">
                            <asp:GridView ID="grdListaHorasCorte" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false" OnRowCommand="grdListaHorasCorte_RowCommand"
                                HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Horario" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoDetalleGRDLSTHORA" Text='<%# Bind ("CODIGO_BATCH_DETALLE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Horario Batch Id" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoCabeceraGRDLSTHORA" Text='<%# Bind ("CODIGO_BATCH_CABECERA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Hora">
                                        <ItemTemplate>
                                            <asp:Label ID="lblHoraGRDLSTHORA" Text='<%# Bind ("HORA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Minutos">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMinutosGRDLSTHORA" Text='<%# Bind ("MINUTOS") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Segundos" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSegundosGRDLSTHORA" Text='<%# Bind ("SEGUNDOS") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                        <ItemStyle ForeColor="Red" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                        <div style="display: none">
                            <asp:Label ID="lblCodigoCabecera" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoDetalle" runat="server"></asp:Label>
                            <asp:Label ID="lblCodigoBatchId" runat="server"></asp:Label>
                            <asp:Label ID="lblCabeceraDetalle" runat="server"></asp:Label>
                            <asp:Label ID="lblMensajeApiUpdateConfigBatch" runat="server"></asp:Label>
                            <asp:Label ID="lblCodeApiUpdateConfigBatch" runat="server"></asp:Label>
                            <asp:Label ID="lblMensajeApiUpdateCronBatch" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label3" runat="server" Text="Resumen Batch" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Fecha pago ciclo actual:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFechaPago" runat="server" CssClass="col-3" Enabled="false">20</asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Fecha consulta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFechaConsulta" runat="server" CssClass="col-3"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaConsulta_CalendarExtender" runat="server"
                                Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3"
                                TargetControlID="txtFechaConsulta">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server"
                                ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label15" runat="server" Text="Proceso OK:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCorrectasBatch" runat="server" CssClass="col-3" Enabled="false">0</asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label14" runat="server" Text="Pendientes:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtPendientesBatch" runat="server" CssClass="col-3" Enabled="false">0</asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Error al cobrar:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtError" runat="server" CssClass="col-3" Enabled="false">0</asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Total:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtTotales" runat="server" CssClass="col-3" Enabled="false">0</asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnConsultar" runat="server" CssClass="col-10" Text="CONSULTAR" Enabled="true" OnClick="btnConsultar_Click" />
                        </div>

                        <div class="col-3 caja">
                            <asp:Button ID="btnExportar" runat="server" CssClass="col-10" Text="EXPORTAR EXCEL" Enabled="true" OnClick="btnExportar_Click" />
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label2" runat="server" Text="Débito en línea" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 15px">
                        <div class="col-1">
                            <asp:RadioButton ID="chbxEjecutarBatch" runat="server" GroupName="BatchGroup" />
                        </div>
                        <div class="col-5">
                            <asp:Label ID="Label6" runat="server" Text="Proceso Débito Automático"></asp:Label>
                        </div>
                        <div class="col-5"></div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 15px">
                        <div class="col-1">
                            <asp:RadioButton ID="chbxEjecutarBatchMora" runat="server" GroupName="BatchGroup" />
                        </div>
                        <div class="col-4">
                            <asp:Label ID="Label8" runat="server" Text="Proceso Débito Automático Mora"></asp:Label>
                        </div>
                        <div class="col-5"></div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnEjecutar" runat="server" CssClass="col-10" Text="EJECUTAR" Enabled="true" OnClick="btnEjecutarBatch_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExportar" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
