<%@ Page Title="Mantenimiento de Instituciones Financieras" Language="C#" AutoEventWireup="true" CodeFile="MantInstitucionesFinancieras.aspx.cs" MasterPageFile="~/principal.master" Inherits="ObligacionesFinancieras_MantInstitucionesFinancieras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">    
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }

        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Mantenimiento de Instituciones Financieras" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-wrap flex-just-s-between caja">
                    <div class="col-9 caja flex flex-wrap flex-just-s-between">
                        <div class="col-3 flex flex-wrap">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-4">
                                    <asp:Label ID="Label14" runat="server" Text="Codigo Inst.:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtCodigoInstitucion" runat="server" Width="50px" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top:5px;">
                                <div class="col-4">
                                <asp:Label ID="Label4" runat="server" Text="Nombre Inst.:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtNombreInstitucion" runat="server" Width="168px"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top:5px;">
                                <div class="col-4">
                                <asp:Label ID="Label5" runat="server" Text="Tipo Id:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:DropDownList ID="ddlTipoId" runat="server" Width="168px">
                                        <asp:ListItem Value="R">RUC</asp:ListItem>
                                        <asp:ListItem Value="E">EXTRANJERO</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top:5px;">
                                <div class="col-4">
                                <asp:Label ID="Label6" runat="server" Text="Num. Identificacion:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtIdInstitucion" runat="server" Width="168px"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top:5px;">
                                <div class="col-4">
                                <asp:Label ID="Label13" runat="server" Text="Tipo Institucion:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:DropDownList ID="ddlTipoInstitucion" runat="server" Width="168px"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="col-3 flex flex-wrap">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-3">
                                    <asp:Label ID="Label7" runat="server" Text="Direccion:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtDireccionInst" runat="server" Width="168px"></asp:TextBox>   
                                </div>
                            </div>                            
                            <div class="col-10 flex flex-wrap" style="margin-top:5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label10" runat="server" Text="Telefono:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtTelefono" runat="server" Width="168px"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top:5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label8" runat="server" Text="Contacto: "></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtContactoInst" runat="server" Width="168px"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top:5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label11" runat="server" Text="Representante:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtRepresentante" runat="server" Width="168px"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top:5px;">
                                <div class="col-3">
                                    <asp:Label ID="Label12" runat="server" Text="Id. Representante:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtIdRepresentante" runat="server" Width="168px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-3 flex flex-wrap">
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5">
                                    <asp:Label ID="Label9" runat="server" Text="Ciudad"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:TextBox ID="txtCiudad" runat="server" Width="168px"></asp:TextBox>   
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <div class="col-5">
                                    <asp:Label ID="Label1" runat="server" Text="Proc. Cont. Otorgamiento"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:DropDownList ID="ddlPCOtorgamiento" runat="server" Width="168px"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <div class="col-5">
                                    <asp:Label ID="Label15" runat="server" Text="Proc. Cont. Provision"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:DropDownList ID="ddlPCProvision" runat="server" Width="168px"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <div class="col-5">
                                    <asp:Label ID="Label16" runat="server" Text="Proc. Cont. Maduracion"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:DropDownList ID="ddlPCMaduracion" runat="server" Width="168px"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <div class="col-5">
                                    <asp:Label ID="Label17" runat="server" Text="Proc. Cont. Pago Credito"></asp:Label>
                                </div>
                                <div class="col-5">
                                    <asp:DropDownList ID="ddlProcContPagoCred" runat="server" Width="168px"></asp:DropDownList>  
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-1 caja flex flex-wrap">
                        <div class="col-10 caja flex flex-align-content-center">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Width="100%" OnClick="btnNuevo_Click"/>
                        </div>
                        <div class="col-10 caja flex flex-align-content-center">
                            <asp:Button ID="btnGrabar" runat="server" CssClass="col-10 bg-high-blue" Text="Guardar"  Width="100%" OnClick="btnGrabar_Click" UseSubmitBehavior="false" OnClientClick="this.disabled = true ; this.value='Guardando...';" />
                        </div>
                    </div>
                </div>

                <div class="col-10 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Lista de Instituciones Financieras" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px;">
                        <asp:GridView ID="grdListaInstituciones" runat="server" AutoGenerateColumns="False" CssClass="table" OnRowCommand="grdListaInstituciones_RowCommand"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%">

                            <Columns>
                                <asp:TemplateField HeaderText="Cod. Empresa" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodEmpresaGRDListaInst" Text='<%# Eval("CODIGO_EMPRESA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Codigo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodInstGRDListaInst" Text='<%# Eval("INS_CODIGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom. Institucion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomInstGRDListaInst" Text='<%# Eval("INS_NOMBRE") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Id." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoIdInstGRDListaInst" Text='<%# Eval("INS_TIPO_IDENTIFICACION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Id">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdInstGRDListaInst" Text='<%# Eval("INS_RUC") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Direccion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDirInstGRDListaInst" Text='<%# Eval("INS_DIRECCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ciudad">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCiudadInstGRDListaInst" Text='<%# Eval("INS_CIUDAD") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Telefono">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTelInstGRDListaInst" Text='<%# Eval("INS_TELEFONO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Contacto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblContInstGRDListaInst" Text='<%# Eval("INS_CONTACTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Representante">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRepInstGRDListaInst" Text='<%# Eval("INS_REPRESENTE") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Id. Representante">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdRepInstoGRDListaInst" Text='<%# Eval("INS_CIREPRESENTANTE") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo. Institucion" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoInstGRDListaInst" Text='<%# Eval("TIPO_ENTIDAD_FINANCIERA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDListaInst" Text='<%# Eval("INS_ESTADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Otorgamiento" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOtorgamientoGRDListaInst" Text='<%# Eval("PROCCONT_OTORGAMIENTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Provision" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblProvisionGRDListaInst" Text='<%# Eval("PROCCONT_PROVISION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Maduracion" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMaduracionGRDListaInst" Text='<%# Eval("PROCCONT_MADURACION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PagoCred" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPagoCredGRDListaInst" Text='<%# Eval("PROCCONT_PAGCRE") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                    <ItemStyle ForeColor="Red" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                        <asp:Label ID="lblCodInstitucion" runat="server" Text="" Visible="false"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
