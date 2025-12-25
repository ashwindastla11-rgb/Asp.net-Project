<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="viewbills.aspx.cs" Inherits="project1.viewbills" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .invoice-container {
            width: 750px;
            margin: auto;
            padding: 25px;
            border: 1px solid #ccc;
            border-radius: 10px;
            font-family: 'Segoe UI', sans-serif;
            background-color: #fff;
        }

        .invoice-container h2 {
            text-align: center;
            margin-bottom: 25px;
            color: #004d00;
        }

        .invoice-container table {
            width: 100%;
            font-size: 16px;
            line-height: 28px;
        }

        .invoice-container hr {
            margin: 25px 0;
            border: none;
            border-top: 1px solid #ddd;
        }

        .table {
            border-collapse: collapse;
            width: 100%;
        }

        .table th, .table td {
            border: 1px solid #ddd;
            padding: 10px;
            text-align: center;
        }

        .table th {
            background-color: #f4f4f4;
            font-weight: 600;
        }

        .total {
            text-align: right;
            font-size: 20px;
            margin-top: 20px;
        }

        .pay-btn {
            display: inline-block;
            margin-top: 25px;
        }
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="invoice-container">
        <h2>🧾 <b>Order Invoice</b></h2>

        <table>
            <tr><td><b>Customer Name</b></td><td>: <asp:Label ID="Label1" runat="server" /></td></tr>
            <tr><td><b>Email</b></td><td>: <asp:Label ID="Label2" runat="server" /></td></tr>
            <tr><td><b>Phone</b></td><td>: <asp:Label ID="Label3" runat="server" /></td></tr>
            <tr><td><b>Order Date</b></td><td>: <asp:Label ID="Label4" runat="server" /></td></tr>
            <tr><td><b>Bill Number</b></td><td>: <asp:Label ID="Label5" runat="server" /></td></tr>
            <tr><td><b>Payment Status</b></td><td>: <asp:Label ID="Label6" runat="server" /></td></tr>
        </table>

        <hr />

        <!-- 🧾 Bill Items Table -->
           <asp:GridView 
    ID="GridView1" 
    runat="server"
    AutoGenerateColumns="True"
    CssClass="table table-bordered table-striped"
    HeaderStyle-Font-Bold="true"
    HeaderStyle-HorizontalAlign="Center">
</asp:GridView>

        <div class="total">
            <b>Total Amount:</b>
            &nbsp;<asp:Label ID="Label7" runat="server" ForeColor="Green" Font-Size="20px" />
        </div>

        <div style="text-align:center;">
            <asp:Button ID="Button1" runat="server"
                Text="Proceed to Payment"
                CssClass="btn btn-primary pay-btn"
                PostBackUrl="~/Account.aspx" />
        </div>
    </div>

</asp:Content>
    <%--<div style="width:650px; margin:auto; padding:20px; border:1px solid #ccc; border-radius:10px; font-family:Segoe UI;">
        
        <h2 style="text-align:center; margin-bottom:20px;">🧾 Order Invoice</h2>

        <table style="width:100%; font-size:16px; line-height:28px;">
            <tr><td><b>Customer Name</b></td><td>: <asp:Label ID="Label1" runat="server" /></td></tr>
            <tr><td><b>Email</b></td><td>: <asp:Label ID="Label2" runat="server" /></td></tr>
            <tr><td><b>Phone</b></td><td>: <asp:Label ID="Label3" runat="server" /></td></tr>
            <tr><td><b>Order Date</b></td><td>: <asp:Label ID="Label4" runat="server" /></td></tr>
            <tr><td><b>Bill Number</b></td><td>: <asp:Label ID="Label5" runat="server" /></td></tr>
            <tr><td><b>Payment Status</b></td><td>: <asp:Label ID="Label6" runat="server" /></td></tr>
        </table>

        <hr style="margin:20px 0;" />

        <!-- 🧾 Bill Items -->
        <asp:GridView ID="GridView1" runat="server"
            CssClass="table table-bordered table-striped"
            AutoGenerateColumns="True">
        </asp:GridView>

        <div style="text-align:right; font-size:20px; margin-top:20px;">
            <b>Total Amount:</b>
            &nbsp;<asp:Label ID="Label7" runat="server" ForeColor="Green" Font-Size="20px" />
        </div>

        <div style="text-align:center; margin-top:25px;">
            <asp:Button ID="Button1" runat="server"
                Text="Payment"
                CssClass="btn btn-primary"
                PostBackUrl="~/Acc and Pay.aspx" />
        </div>

    </div>
</asp:Content>--%>
