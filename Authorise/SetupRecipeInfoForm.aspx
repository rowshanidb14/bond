<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="SetupRecipeInfoForm.aspx.cs" Inherits="Authorise_SetupRecipeInfoForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
    .style3
    {
        height: 21px;
            width: 106px;
        }
        .style4
        {
            width: 214px;
        }
        .style6
        {
            width: 216px;
        }
        .style7
        {
            height: 21px;
            width: 187px;
        }
        .style8
        {
            width: 118px;
        }
        .style9
        {
            width: 16px;
        }
        .style10
        {
            height: 21px;
            width: 16px;
        }
        .style11
        {
        }
        .style12
        {
            width: 187px;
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
            
            
            style="font-size: medium; color: #000099; font-weight: bold; background-color: #FF99FF;" 
            class="style9">
            &nbsp;</td>
        <td align="center" colspan="2" 
            style="font-size: medium; color: #000099; font-weight: bold; background-color: #FF99FF;">
            Setup Supplier</td>
        <td align="center" 
            style="font-size: medium; color: #000099; font-weight: bold; background-color: #FF99FF;">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            &nbsp;</td>
        <td class="style12">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            &nbsp;</td>
        <td class="style12">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            &nbsp;</td>
        <td class="style12">
            <asp:Label ID="lblsl" runat="server"></asp:Label>
        </td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            Recipe Name</td>
        <td class="style12">
            <asp:TextBox ID="TextBox4" runat="server" Width="178px" ReadOnly="True"></asp:TextBox>
            &nbsp;</td>
        <td class="style6" rowspan="7" valign="top">
            <asp:GridView ID="GridView1" runat="server" Width="527px">
            </asp:GridView>   
        </td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            Color</td>
        <td class="style12">
            <asp:TextBox ID="TextBox2" runat="server" Width="178px" ReadOnly="True"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            Weight</td>
        <td class="style12">
            <asp:TextBox ID="TextBox3" runat="server" Width="178px" ReadOnly="True"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="style10">
            </td>
        <td class="style3">
            Status</td>
        <td class="style7">
            <asp:CheckBox ID="chkapprv" runat="server" Text="Active" />
            </td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            &nbsp;</td>
        <td class="style12">
            <asp:Button ID="Button1" runat="server" Text="Update" Width="72px" 
                onclick="Button1_Click" />
            &nbsp;&nbsp;&nbsp;
        </td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11" colspan="2">
            <asp:GridView ID="GridView2" runat="server" Width="310px">
                <Columns>
                    <asp:TemplateField ControlStyle-BackColor="Red" ControlStyle-Font-Bold="true" 
                        ControlStyle-ForeColor="Aqua" HeaderText="Update">
                        <ItemTemplate>
                            <asp:CheckBox ID="ChbUpdate" runat="server" AutoPostBack="true" 
                                oncheckedchanged="ChbUpdate_CheckedChanged" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            &nbsp;</td>
        <td class="style12">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style10">
            &nbsp;</td>
        <td class="style11">
            &nbsp;</td>
        <td class="style12">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    </table></ContentTemplate></asp:UpdatePanel>
</asp:Content>

