<%@ Page Title="Account" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Account.aspx.cs" Inherits="project1.Account" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .container {
            margin: 40px auto;
            width: 80%;
            background: #fff;
            border-radius: 10px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
            padding: 25px 35px;
        }

        h2 {
            text-align: center;
            color: #007bff;
            margin-bottom: 20px;
        }

        .btn-link {
            background: none;
            border: none;
            color: #007bff;
            font-size: 16px;
            margin: 5px 15px;
            cursor: pointer;
            text-decoration: underline;
        }

        .btn-link:hover {
            color: #0056b3;
        }

        .form-control {
            width: 80%;
            padding: 8px;
            margin: 8px 0;
            border: 1px solid #ccc;
            border-radius: 5px;
        }

        .btn-submit {
            background-color: #007bff;
            color: white;
            border: none;
            padding: 8px 16px;
            border-radius: 6px;
            cursor: pointer;
        }

        .btn-submit:hover {
            background-color: #0056b3;
        }

        .message {
            color: red;
            font-weight: bold;
            margin-top: 10px;
            display: block;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <h2>Account Management</h2>

        <!-- Navigation -->
        <asp:LinkButton ID="lnkAddAccount" runat="server" CssClass="btn-link" OnClick="lnkAddAccount_Click">Add Account</asp:LinkButton>
        <asp:LinkButton ID="lnkPayment" runat="server" CssClass="btn-link" OnClick="lnkPayment_Click">Payment</asp:LinkButton>

        <hr />

        <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">

            <!-- View 1: Add Account -->
            <asp:View ID="View_AddAccount" runat="server">
                <h3>Add New Account</h3>

                <asp:Label runat="server" Text="Account Type:" />
                <asp:TextBox ID="txtAcctType" runat="server" CssClass="form-control" />

                <asp:Label runat="server" Text="Bank Name:" />
                <asp:TextBox ID="txtBankName" runat="server" CssClass="form-control" />

                <asp:Label runat="server" Text="Account Number:" />
                <asp:TextBox ID="txtAcctNumber" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtAcctNumber_TextChanged" />

                <asp:Label runat="server" Text="Balance Amount:" />
                <asp:TextBox ID="txtBalance" runat="server" CssClass="form-control" />

                <asp:Button ID="btnAddAcct" runat="server" CssClass="btn-submit" Text="Add Account" OnClick="btnAddAcct_Click" />
                <asp:Label ID="lblMsg" runat="server" CssClass="message" />
            </asp:View>

            <!-- View 2: Payment -->
            <asp:View ID="View_Payment" runat="server">
                <h3>Payment Section</h3>

                <asp:Label runat="server" Text="Account Number:" />
                <asp:TextBox ID="txtPayAcct" runat="server" CssClass="form-control" OnTextChanged="txtPayAcct_TextChanged" />

                <asp:Label runat="server" Text="Amount to Pay:" />
                <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" />

                <asp:Button ID="btnPay" runat="server" CssClass="btn-submit" Text="Pay Now" OnClick="btnPay_Click" />
                <asp:Label ID="lblPayMsg" runat="server" CssClass="message" />
            </asp:View>

        </asp:MultiView>
    </div>
</asp:Content>



    



