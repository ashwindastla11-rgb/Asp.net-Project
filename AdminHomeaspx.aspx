<%@ Page Title="Admin Home" Language="C#" MasterPageFile="~/Site1.Master" 
    AutoEventWireup="true" CodeBehind="AdminHomeaspx.aspx.cs" Inherits="project1.WebForm3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background-color: #f4f6f9;
        }

        .admin-dashboard {
            display: flex;
            justify-content: center;
            align-items: flex-start;
            flex-wrap: wrap;
            gap: 2rem;
            padding: 60px 20px;
        }

        .admin-card {
            background: #ffffff;
            border: 1px solid #e0e0e0;
            border-radius: 12px;
            padding: 40px;
            width: 320px;
            text-align: center;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }

        .admin-card:hover {
            transform: translateY(-6px);
            box-shadow: 0 6px 18px rgba(0, 0, 0, 0.15);
        }

        .admin-card h3 {
            font-size: 22px;
            color: #007bff;
            margin-bottom: 10px;
            font-weight: 600;
        }

        .admin-links {
            display: flex;
            flex-direction: column;
            gap: 15px;
            margin-top: 20px;
        }

        .admin-links a {
            text-decoration: none;
            background-color: #007bff;
            color: white;
            padding: 12px 18px;
            border-radius: 6px;
            font-weight: 600;
            transition: background-color 0.3s ease, transform 0.2s ease;
        }

        .admin-links a:hover {
            background-color: #0056b3;
            transform: scale(1.05);
        }

        .admin-icon {
            font-size: 40px;
            color: #007bff;
            margin-bottom: 15px;
        }

        .admin-footer {
            text-align: center;
            margin-top: 40px;
            color: #888;
            font-size: 14px;
        }
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="admin-dashboard">

        <!-- CATEGORY SECTION -->
        <div class="admin-card">
            <div class="admin-icon">📂</div>
            <h3>Category Management</h3>
            <div class="admin-links">
                <asp:LinkButton ID="LinkButton3" runat="server" PostBackUrl="~/Addcategory.aspx">➕ Add Category</asp:LinkButton>
                <asp:LinkButton ID="LinkButton5" runat="server" PostBackUrl="~/editcategory.aspx">✏️ Edit Category</asp:LinkButton>
            </div>
        </div>

        <!-- PRODUCT SECTION -->
        <div class="admin-card">
            <div class="admin-icon">🛒</div>
            <h3>Product Management</h3>
            <div class="admin-links">
                <asp:LinkButton ID="LinkButton4" runat="server" PostBackUrl="~/Addproduct.aspx">➕ Add Product</asp:LinkButton>
                <asp:LinkButton ID="LinkButton6" runat="server" PostBackUrl="~/Editproductaspx.aspx">✏️ Edit Product</asp:LinkButton>
            </div>
        </div>

        <!-- VIEW PAYMENT DETAILS -->
        <div class="admin-card">
            <div class="admin-icon">💳</div>
            <h3>Payments</h3>
            <div class="admin-links">
                <asp:LinkButton ID="lnkViewPayments" runat="server" PostBackUrl="~/ViewPayments.aspx">📄 View Payment Details</asp:LinkButton>
            </div>
        </div>

        <!-- VIEW FEEDBACK -->
        <div class="admin-card">
            <div class="admin-icon">💬</div>
            <h3>Feedback</h3>
            <div class="admin-links">
                <asp:LinkButton ID="lnkViewFeedback" runat="server" PostBackUrl="~/ViewFeedback.aspx">📄 View Feedback</asp:LinkButton>
            </div>
        </div>

        <!-- VIEW ACTIVE USERS -->
        <div class="admin-card">
            <div class="admin-icon">👥</div>
            <h3>Users</h3>
            <div class="admin-links">
                <asp:LinkButton ID="lnkViewUsers" runat="server" PostBackUrl="~/ViewActiveUsers.aspx">📄 View Active Users</asp:LinkButton>
            </div>
        </div>

    </div>

    <div class="admin-footer">
        © 2025 Admin Dashboard — Manage Categories & Products
    </div>

</asp:Content>

