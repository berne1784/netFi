<%@ Page Language="C#" Title="Mantenimiento Metas Colocaciones" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="MantMetasColocaciones.aspx.cs" Inherits="Mantenimiento_MantMetasColocaciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
     <script type="text/javascript">
         Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
         function EndRequestHandler(sender, args) {
             setScrollPosSucursale();
         }

         function saveScrollPostSucursales() {
             try {
                 document.getElementById("<%=scrollPosSucursales.ClientID%>").value = document.getElementById("divSucursales").scrollTop;
            }
            catch (ex) { };
        }
         function setScrollPosSucursale() {
            try {
                document.getElementById("divSucursales").scrollTop = document.getElementById("<%=scrollPosSucursales.ClientID%>").value;
             }
             catch (ex1) { };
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
    <input type="hidden" id="scrollPosSucursales" name="scrollPosFactPend" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" /> 

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Metas de Agencias" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            
            <div class="col-10 caja flex flex-just-center tablaFija" >
                <table runat="server">
                    <tr>
                        <td>
                            <asp:FileUpload ID="FileUploadMeta" runat="server" AllowMultiple="false" Visible="true"/>                            
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="btnSubidaExcel" Text="Cargar Archivo" OnClick="btnSubidaExcel_Click" runat="server" CssClass="col-10" CausesValidation="true" Visible="true"/>
                        </td>
                    </tr>
                </table>                    
            </div>
            
            <div class="col-10 flex flex-just-center">
                <div class="col-8 caja">
                    <div id="divSucursales"  class="col-10 tablaFija" style="overflow-y: scroll; height: 500px">
                        <asp:GridView ID="grdSucursalesMetas" AutoGenerateColumns="False" Width="100%" OnRowCancelingEdit="grdSucursalesMetas_RowCancelingEdit"
                            OnRowEditing="grdSucursalesMetas_RowEditing" OnRowUpdating="grdSucursalesMetas_RowUpdating"
                            GridLines="None" CssClass="table" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSucursalGRDSUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_sucursal")%> '></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionSucursalGRDSUC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "sucursal")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Colocación bruta">
                                    <EditItemTemplate>
                                        $<asp:TextBox ID="txtColocaBrutaGRDSUC" CssClass="col-5 txt-align-right" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "colocacion_bruta")).ToString("#####0.00")%> '></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" TargetControlID="txtColocaBrutaGRDSUC"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtColocaBrutaGRDSUC">
                                        </asp:FilteredTextBoxExtender>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        $<asp:Label ID="lblColocaBrutaGRDSUC" Text='<%# Convert.ToDecimal(Eval("colocacion_bruta")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Colocación neta">
                                    <EditItemTemplate>
                                        $<asp:TextBox ID="txtColocaNetaGRDSUC" CssClass="col-5 txt-align-right" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "colocacion_neta")).ToString("#####0.00")%> '></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" TargetControlID="txtColocaNetaGRDSUC"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtColocaNetaGRDSUC">
                                        </asp:FilteredTextBoxExtender>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        $<asp:Label ID="lblColocaNetaGRDSUC" Text='<%# Convert.ToDecimal(Eval("colocacion_neta")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Captación neta">
                                    <EditItemTemplate>
                                        $<asp:TextBox ID="txtCaptaNetaGRDSUC" CssClass="col-5 txt-align-right" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "captacion_neta")).ToString("#####0.00")%> '></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" TargetControlID="txtCaptaNetaGRDSUC"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCaptaNetaGRDSUC">
                                        </asp:FilteredTextBoxExtender>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        $<asp:Label ID="lblCaptaNetaGRDSUC" Text='<%# Convert.ToDecimal(Eval("captacion_neta")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cartera improductiva">
                                    <EditItemTemplate>
                                        $<asp:TextBox ID="txtCarteraImproGRDSUC" CssClass="col-5 txt-align-right" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "cartera_improductiva")).ToString("#####0.00")%> '></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" TargetControlID="txtCarteraImproGRDSUC"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCarteraImproGRDSUC">
                                        </asp:FilteredTextBoxExtender>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        $<asp:Label ID="lblCarteraImproGRDSUC" Text='<%# Convert.ToDecimal(Eval("cartera_improductiva")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Provisión">
                                    <EditItemTemplate>
                                        $<asp:TextBox ID="txtCarteraProvisionGRDSUC" CssClass="col-5 txt-align-right" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "colocacion_provision")).ToString("#####0.00")%> '></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" TargetControlID="txtCarteraProvisionGRDSUC"
                                            FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCarteraProvisionGRDSUC">
                                        </asp:FilteredTextBoxExtender>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        $<asp:Label ID="lblCarteraProvisionGRDSUC" Text='<%# Convert.ToDecimal(Eval("colocacion_provision")).ToString("#####0.00") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Aperturas de cuentas">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtAperCuenGRDSUC" CssClass="col-5 txt-align-right" runat="server" Text='<%# Convert.ToInt32(DataBinder.Eval(Container.DataItem, "aperturas_de_cuentas")).ToString()%> '></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender41" TargetControlID="txtAperCuenGRDSUC"
                                            FilterType="Custom, Numbers" ValidChars="" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtAperCuenGRDSUC">
                                        </asp:FilteredTextBoxExtender>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblAperCuenGRDSUC" Text='<%# Convert.ToInt32(Eval("aperturas_de_cuentas")).ToString() %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="T/C">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtTCGRDSUC" CssClass="col-5 txt-align-right" runat="server" Text='<%# Convert.ToInt32(DataBinder.Eval(Container.DataItem, "t_c")).ToString()%> '></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" TargetControlID="txtTCGRDSUC"
                                            FilterType="Custom, Numbers" ValidChars="" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTCGRDSUC">
                                        </asp:FilteredTextBoxExtender>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblTCGRDSUC" Text='<%# Convert.ToInt32(Eval("t_c")).ToString() %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="T/D">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtTDGRDSUC" CssClass="col-5 txt-align-right" runat="server" Text='<%# Convert.ToInt32(DataBinder.Eval(Container.DataItem, "t_d")).ToString()%> '></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" TargetControlID="txtTDGRDSUC"
                                            FilterType="Custom, Numbers" ValidChars="" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTDGRDSUC">
                                        </asp:FilteredTextBoxExtender>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblTDGRDSUC" Text='<%# Convert.ToInt32(Eval("t_d")).ToString() %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtObservacionesGRDSUC" CssClass="col-8 txt-align-right" TextMode="MultiLine" Height="50px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "observaciones_meta")%> '></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDSUC" Text='<%# Eval("observaciones_meta") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Creacion">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtFechaCreacion" CssClass="col-8 txt-align-right" TextMode="SingleLine" runat="server" Text='<%# Bind("fecha_creacion", "{0:dd/MM/yyyy}") %>' AutoPostBack="true" OnTextChanged="txtFechaCreacion_TextChanged"></asp:TextBox>                                       
                                        <asp:CalendarExtender ID="txtFechaCreacion_CalEntender" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaCreacion" />
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCreacion" Text='<%# Eval("fecha_creacion", "{0:dd/MM/yyyy}") %>' runat="server"></asp:Label>        
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Fin">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtFechaFin" CssClass="col-8 txt-align-right" TextMode="SingleLine" runat="server" Text='<%# Bind("fecha_fin","{0:dd/MM/yyyy}") %>' AutoPostBack="true" OnTextChanged="txtFechaFin_TextChanged" Enabled="false"></asp:TextBox>                                        
                                        <asp:CalendarExtender ID="txtFechaFin_CalEntender" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFin" />
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaFin" Text='<%# Eval("fecha_fin", "{0:dd/MM/yyyy}") %>' runat="server"></asp:Label>       
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Left">
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update"><i class="fa fa-check txt-big color-algal-fuel" style="margin-right: 8px;"></i></asp:LinkButton>
                                        <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel"><i class="fa fa-ban txt-big color-desire"></i></asp:LinkButton>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit"><i class="txt-big color-orange-hibiscus fa fa-pencil"></i></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubidaExcel"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
