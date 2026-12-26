<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="Test.aspx.cs" Inherits="Authorise_Test" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <p>
        <asp:Button ID="Button1" runat="server" Height="28px" OnClick="Button1_Click" Text="Load" Width="62px" />
        <asp:GridView ID="GridView1"  runat="server">
        </asp:GridView>
    </p>
    <p>
        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Execute" />
        <asp:Button ID="Button3" runat="server" Text="Execute" OnClick="Button3_Click" />
    &nbsp;</p>


</asp:Content>

