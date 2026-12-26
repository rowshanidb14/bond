<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="SetupAgent.aspx.cs" Inherits="Authorise_SetupAgent" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
        }
        .style3
        {
            width: 138px;
        }
        .style4
        {
            width: 27px;
        }
        .style5
        {
            width: 221px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
<table class="style1" style="width: 98%">
    <tr>
        <td align="center" colspan="5" 
            style="font-size: medium; color: #000099; font-weight: bold; background-color: #FF99FF;">
            Setup Agent/CNF</td>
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
            Agent Name</td>
        <td>
            <asp:TextBox ID="TextBox1" runat="server" Width="186px"></asp:TextBox>
            &nbsp;<asp:Button ID="Button3" runat="server" onclick="Button3_Click" Text="Find" 
                Width="63px" />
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
            Agent Address</td>
        <td>
            <asp:TextBox ID="TextBox2" runat="server" Width="186px"></asp:TextBox>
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
            <asp:Button ID="Button1" runat="server" Text="Save" Width="63px" 
                onclick="Button1_Click" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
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
            
        </td>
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

