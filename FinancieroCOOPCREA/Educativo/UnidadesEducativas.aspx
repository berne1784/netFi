<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UnidadesEducativas.aspx.cs" Inherits="Educativo_UnidadesEducativas" MasterPageFile="~/principal.master" Title="" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayLG(vari) {
            if (vari == 'DIR') {
                document.getElementById('<%=txtCodLug.ClientID %>').value = document.getElementById('hidCodL1').value;
                document.getElementById('<%=txtDescLug.ClientID %>').value = document.getElementById('hidNomL1').value;                
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel" runat="server">

        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <table width="100%" style="align-content: center">
                <tr>
                    <td align="center">
                        <legend>
                            <asp:Label ID="Label5" runat="server" Text="Mantenimiento Unidades Educativas" CssClass="etiquetaCabeceraFormulario" Font-Size="25px"></asp:Label>
                        </legend>
                    </td>
                </tr>
            </table>

            <br />

            <table width="100%">
                <tr>
                    <td valign="top">
                        <fieldset>
                            <legend class="etiquetaCabeceraFormulario">Ingreso de Información</legend>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label></td>
                                    <td>
                                        <asp:TextBox ID="txtCodUE" runat="server" Width="40px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator1"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtCodUE"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                    <td>Nombre:</td>
                                    <td colspan="4">
                                        <asp:TextBox ID="txtNombreUE" runat="server" Width="300px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator11"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtNombreUE"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>RUC:</td>
                                    <td>
                                        <asp:TextBox ID="txtRucUE" runat="server"></asp:TextBox></td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator2"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtRucUE"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                    <td>Representante:</td>
                                    <td colspan="5">
                                        <asp:TextBox ID="txtRepresentanteUE" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator10"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtRepresentanteUE"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Lugar Direccion:</td>
                                    <td colspan="8">
                                        <asp:TextBox ID="txtCodLug" runat="server" Width="80px" Enabled="False"></asp:TextBox><asp:TextBox ID="txtDescLug" runat="server" Width="260px" Enabled="False"></asp:TextBox><asp:LinkButton ID="lnkBuscarLugar" runat="server" Text="...." Font-Size="20px" OnClick="lnkBuscarLugar_Click"></asp:LinkButton>
                                        <input id="hidCodL1" type="hidden" /><input id="hidNomL1" type="hidden" />                                        
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator3"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtCodLug"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Calle Principal:</td>
                                    <td>
                                        <asp:TextBox ID="txtCallePrincipal" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator4"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtCallePrincipal"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                    <td>Sector:</td>
                                    <td>
                                        <asp:TextBox ID="txtSector" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator9"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtSector"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Calle Secundaria:</td>
                                    <td>
                                        <asp:TextBox ID="txtCalleSecundaria" runat="server"></asp:TextBox></td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator5"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtCalleSecundaria"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                    <td>Barrio:</td>
                                    <td>
                                        <asp:TextBox ID="txtBarrio" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator8"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtBarrio"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>Numero de Casa:</td>
                                    <td>
                                        <asp:TextBox ID="txtNumcasa" runat="server"></asp:TextBox></td>
                                    <td>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator6"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtNumcasa"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                    <td>Referencia:</td>
                                    <td>
                                        <asp:TextBox ID="txtReferencia" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                                        ID="RequiredFieldValidator7"
                                                        runat="server"
                                                        Text="*"
                                                        ForeColor="Red"
                                                        ErrorMessage=""
                                                        ControlToValidate="txtReferencia"
                                                        ValidationGroup="uedu"
                                                        SetFocusOnError="True"
                                                        Display="Dynamic" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label6" runat="server" Text="Num.Cuenta: "></asp:Label>

                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtNumCuenta" runat="server"></asp:TextBox>
                                    </td>
                                    <td>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label7" runat="server" Text="Cod.Producto: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtCodProducto" runat="server" Width="50px"></asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5" align="center">
                                        <br />
                                        <asp:ImageButton ID="ibNuevo" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/new.png" ToolTip="Nuevo" OnClick="ibNuevo_Click" />
                                        <asp:ImageButton ID="ibGuardar" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/Save.png" ToolTip="Grabar" OnClick="ibGuardar_Click" ValidationGroup="uedu" />
                                        <asp:ImageButton ID="ibEliminar" runat="server" Width="50px" Height="50px" ImageUrl="~/icon/Eliminar1.png" ToolTip="Eliminar" OnClick="ibEliminar_Click" ValidationGroup="uedu" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>

                    <td valign="top">
                        <fieldset>
                            <legend class="etiquetaCabeceraFormulario">Listado</legend>
                            <asp:Panel ID="Panel1" runat="server" Height="400px" ScrollBars="Vertical">
                                <asp:GridView ID="grdListado" runat="server" CssClass="mGrid" AutoGenerateColumns="False" EmptyDataText="No hay datos..." Width="100%" OnRowCommand="grdListado_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodU" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CODIGO_UNID_EDUCA") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nombre">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNomU" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("NOMBRE") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Representante">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRepresentanteU" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("REPRESENTANTE") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="RUC">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRUCU" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("RUC") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Lugar Direccion" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLugar" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("LUGAR_DIR") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Calle principal" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCallePrinc" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CALLE_PRIN") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Calle Secundaria" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCalleSecu" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("CALLE_SECU") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Numero de casa" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroCasa" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("NUMEROCASA") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sector" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSector" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("SECTOR") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Barrio" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBarrio" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("BARRIO") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Referencia" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReferencia" runat="server" ReadOnly="true"
                                                    Text='<%# Eval("REFERENCIA") %>' Width="87px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </fieldset>
                    </td>
                </tr>
            </table>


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
                <iframe id="Iframe1" frameborder="0" runat="server"
                    style="height: 500px; width: 900px;" scrolling="auto"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
