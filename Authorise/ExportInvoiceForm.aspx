<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ExportInvoiceForm.aspx.cs" Inherits="Authorise_ExportInvoiceForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
        }
        .style4
        {
            width: 272px;
        }
        .style5
        {
    }
    .style6
    {
        height: 25px;
    }
        .style9
        {
            height: 26px;
        }
        .style12
    {
        height: 9px;
    }
    .style13
    {
        height: 6px;
    }
        .style16
        {
            width: 24px;
            height: 7px;
        }
        .style17
        {
            height: 7px;
        }
        .style18
        {
            width: 24px;
        }
        .style19
        {
            width: 24px;
            height: 26px;
        }
        .style20
        {
            width: 24px;
            height: 9px;
        }
        .style21
        {
            width: 127px;
        }
        .style22
        {
            height: 26px;
            width: 127px;
        }
        .style23
        {
            height: 9px;
            width: 127px;
        }
        .style24
        {
            height: 7px;
            width: 127px;
        }
        .style25
        {
            width: 77px;
        }
        .style26
        {
            width: 77px;
            height: 26px;
        }
        .style27
        {
            width: 77px;
            height: 9px;
        }
        .style28
        {
            width: 77px;
            height: 7px;
        }
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


    <table class="style1" style="width: 100%">
    <tr>
        <td align="center" 
            style="font-size: large; color: #FFFFFF; font-weight: bold; background-color: #663300; font-family: 'times New Roman', Times, serif;" 
            class="style6" colspan="6">
            EXPORT INVOICE FORM</td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            <asp:Label ID="lbldocsl" runat="server"></asp:Label>
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            Invoice No</td>
        <td class="style5" colspan="4">
            <asp:TextBox ID="txtinvno" runat="server" Width="300px" AutoPostBack="True" 
                ontextchanged="txtinvno_TextChanged"></asp:TextBox>
                <asp:AutoCompleteExtender ID="txtinvno_AutoCompleteExtender" runat="server" ServiceMethod="Searchinv" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtinvno">
                        </asp:AutoCompleteExtender>
            &nbsp;<asp:Image ID="Image1" runat="server" Height="17px" 
                ImageUrl="~/site photo/Tic.png" Width="41px" />
            &nbsp;
            <asp:Button ID="Button5" runat="server" Font-Bold="True" ForeColor="Maroon" 
                onclick="Button5_Click" Text="Rmove" 
                ToolTip="You can remove this invoice if certificate did not created yet !" 
                onclientclick="return confirm('Are you sure to Delete?');" />
            &nbsp;&nbsp;<asp:Label ID="lblmsg" runat="server" Font-Bold="True" ForeColor="Red" 
                Text="Invoice No already exist.."></asp:Label>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            Invoice Date</td>
        <td class="style5">
            <asp:TextBox ID="txtinvdate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtinvdate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtinvdate">
            </asp:CalendarExtender>
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            Exporter</td>
        <td>
            <asp:TextBox ID="txtexporter" runat="server" Width="300px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            LC / PO</td>
        <td class="style5">
            <asp:TextBox ID="txtdocno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            Exporter Address</td>
        <td rowspan="2">
            <asp:TextBox ID="txtexportaddress" runat="server" Height="43px" TextMode="MultiLine" 
                Width="300px" ReadOnly="True"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            Type</td>
        <td class="style5">
            <asp:DropDownList ID="Dropdoctype" runat="server" Height="22px" Width="300px">
                <asp:ListItem>LC</asp:ListItem>
                <asp:ListItem>PO</asp:ListItem>
                <asp:ListItem>Others</asp:ListItem>
            </asp:DropDownList>
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            LC/PO Date</td>
        <td class="style5">
            <asp:TextBox ID="txtdocdate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtdocdate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtdocdate">
            </asp:CalendarExtender>
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            Buyer</td>
        <td>
            <asp:DropDownList ID="dropbuyer" runat="server" 
                onselectedindexchanged="agent0_SelectedIndexChanged" AutoPostBack="True" AppendDataBoundItems="true">  
            </asp:DropDownList>
            &nbsp;<asp:LinkButton ID="LinkButton5" runat="server" 
                onclick="LinkButton5_Click">Refresh</asp:LinkButton>
        </td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            BL No</td>
        <td class="style5">
            <asp:TextBox ID="txtblno" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            Buyer Address</td>
        <td rowspan="2">
            <asp:TextBox ID="txtbuyeraddress" runat="server" Height="43px" TextMode="MultiLine" 
                Width="300px" ReadOnly="True"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="style19">
            </td>
        <td class="style9">
            BL Date</td>
        <td class="style9">
            <asp:TextBox ID="txtbldate" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
          <%--  <asp:CalendarExtender ID="txtbldate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtbldate">
            </asp:CalendarExtender>--%>
        </td>
        <td class="style26">
            </td>
        <td class="style22">
            </td>
    </tr>
    <tr>
        <td class="style20">
            </td>
        <td class="style12">
            </td>
        <td class="style12">
            </td>
        <td class="style27">
            </td>
        <td class="style23">
            </td>
        <td class="style12">
            </td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            <asp:Button ID="Button1" runat="server" Text="Step 1" onclick="Button1_Click" 
                Width="107px" />
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            <asp:Label ID="lblinvsl" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;<asp:Button ID="Button6" runat="server" onclick="Button6_Click" 
                onclientclick="return confirm('Are you sure to update?');" Text="Update" />
        </td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            &nbsp;</td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            Recipe Name</td>
        <td class="style5">
            <asp:DropDownList ID="Droprecipename" runat="server" AutoPostBack="True" 
                onselectedindexchanged="Droprecipename_SelectedIndexChanged" Width="300px">
                
            </asp:DropDownList>
            &nbsp;<asp:Label ID="Label4" runat="server"></asp:Label>
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            Total PCS</td>
        <td>
            <asp:TextBox ID="txtqtypcs" runat="server" Width="300px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td align="center" colspan="2" rowspan="4">
            <div  style ="overflow:scroll; height:200px; width:400px">
            <asp:GridView ID="GridView2" runat="server" Font-Bold="False" 
                Font-Size="X-Small" 
                ToolTip="If the opening quantity is zero import first or change receipe....">
                <HeaderStyle Font-Size="X-Small" BackColor="#003399" ForeColor="White" />
                <RowStyle Font-Size="X-Small" />
                <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
            </asp:GridView>
                </div>
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            Total Quantity</td>
        <td>
            <asp:TextBox ID="txtqty" runat="server" Width="300px"></asp:TextBox>
         </td>
    </tr>
        <tr>
            <td class="style19">
                </td>
            <td class="style26">
                </td>
            <td class="style22">
                Total Amount</td>
            <td class="style9">
                <asp:TextBox ID="txttotal" runat="server" Width="300px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style16">
                </td>
            <td class="style28">
                </td>
            <td class="style24">
                Total Carton</td>
            <td class="style17">
                <asp:TextBox ID="txttotlcarton" runat="server" Height="22px" Width="235px"></asp:TextBox>
                &nbsp;<asp:DropDownList ID="Dropcartontype" runat="server" Width="60px" 
                    DataSourceID="SqlDataSource1" DataTextField="UnitName" 
                    DataValueField="UnitName">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:BondDBConnectionString %>" 
                    SelectCommand="SELECT [UnitName] FROM [UnitInfoTab] ORDER BY [UnitName]">
                </asp:SqlDataSource>
                </td>
        </tr>
        <tr>
            <td class="style20">
                &nbsp;</td>
            <td class="style27">
                &nbsp;</td>
            <td class="style23">
                &nbsp;</td>
            <td class="style12">
                &nbsp;</td>
        </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            <asp:Button ID="Button2" runat="server" Text="Submit" Width="108px" 
                onclick="Button2_Click" />
        </td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style13" bgcolor="Maroon" colspan="6">
            </td>
    </tr>
    <tr>
        <td class="style19">
            </td>
        <td class="style9">
            Invoice NO</td>
        <td>
            <asp:TextBox ID="txtdocnosear" runat="server" Width="128px"></asp:TextBox>
            <asp:Button ID="Button4" runat="server" Height="23px" onclick="Button4_Click" 
                Text="Find" />
        </td>
        <td class="style26">
            </td>
        <td class="style22">
            </td>
        <td class="style9">
            </td>
    </tr>
    <tr>
        <td align="center" class="style2" colspan="6">
            <asp:GridView ID="GridView1" runat="server" Width="828px">
             <Columns>
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption" ControlStyle-ForeColor="Aqua" ControlStyle-Font-Bold="true" HeaderText="Select">
                                    <ItemTemplate>
                                     <asp:CheckBox ID="CheckBox1" AutoPostBack="true" runat="server" 
                oncheckedchanged="CheckBox1_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                </Columns>
            </asp:GridView> 
        </td>
    </tr>
    <tr>
        <td class="style18">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            &nbsp;</td>
        <td class="style25">
            &nbsp;</td>
        <td class="style21">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
</table></ContentTemplate></asp:UpdatePanel>
</asp:Content>

