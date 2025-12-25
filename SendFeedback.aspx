<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" 
    CodeBehind="SendFeedback.aspx.cs" Inherits="project1.SendFeedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div style="width:500px; margin:auto; padding:20px;">

        <!-- SUBJECT -->
        <div style="margin-bottom:15px;">
            <asp:Label ID="Label1" runat="server" Text="Subject" Font-Size="Medium"></asp:Label><br />
            <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" Width="100%"></asp:TextBox>
        </div>

        <!-- BODY -->
        <div style="margin-bottom:15px;">
            <asp:Label ID="Label2" runat="server" Text="Body" Font-Size="Medium"></asp:Label><br />
            <asp:TextBox ID="txtBody" runat="server" TextMode="MultiLine"
                CssClass="form-control" Width="100%" Height="150px"></asp:TextBox>
        </div>

        <!-- SEND BUTTON -->
        <asp:Button ID="btnSend" runat="server" Text="Send Reply"
            CssClass="btn btn-primary" OnClick="btnSend_Click" />

        <br /><br />

        <!-- STATUS LABEL -->
        <asp:Label ID="lblStatus" runat="server" Visible="false"></asp:Label>

    </div>

</asp:Content>

