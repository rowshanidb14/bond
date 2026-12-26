<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="SetupBuyerForm.aspx.cs" Inherits="Authorise_SetupBuyerForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
        }
        .style3
        {
            width: 167px;
        }
        .style4
        {
            width: 28px;
        }
        .style5
        {
            width: 226px;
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
        <td align="center" colspan="5" 
            style="font-size: medium; color: #000099; font-weight: bold; background-color: #FF99FF;">
            Setup Buyer</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            <asp:Label ID="Label1" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            Buyer Name</td>
        <td>
            <asp:TextBox ID="TextBox1" runat="server" Width="178px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            Address 1</td>
        <td>
            <asp:TextBox ID="TextBox2" runat="server" Width="178px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            Address 2</td>
        <td>
            <asp:TextBox ID="TextBox3" runat="server" Width="178px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            Phone NO</td>
        <td>
            <asp:TextBox ID="TextBox4" runat="server" Width="178px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            Remarks</td>
        <td>
            <asp:TextBox ID="TextBox5" runat="server" Width="178px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            <asp:Button ID="Button1" runat="server" Text="Save" Width="66px" 
                onclick="Button1_Click" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button2" runat="server" Text="Update" onclick="Button2_Click" />
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            Buyer Name</td>
        <td>
            <asp:TextBox ID="TextBox6" runat="server" Width="178px"></asp:TextBox>
            &nbsp;
            <asp:Button ID="Button3" runat="server" onclick="Button3_Click" Text="Search" 
                Width="66px" />
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td align="center" class="style2" colspan="5">
            <asp:GridView ID="GridView1" runat="server" Width="475px">
             <Columns>
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption" ControlStyle-ForeColor="Aqua" ControlStyle-Font-Bold="true" HeaderText="VIEW">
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
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
</table></ContentTemplate></asp:UpdatePanel>
</asp:Content>

