<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="project1.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background: linear-gradient(135deg, #f9fafb, #e2e8f0);
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            color: #111827;
        }

        .login-container {
            display: flex;
            justify-content: center;
            align-items: center;
            height: 85vh;
        }

        .login-card {
            background: #ffffff;
            border-radius: 15px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.15);
            padding: 40px 50px;
            width: 350px;
            text-align: center;
        }

        .login-card h2 {
            color: #007bff;
            margin-bottom: 30px;
            font-weight: 600;
            letter-spacing: 1px;
        }

        .form-group {
            margin-bottom: 20px;
            text-align: left;
        }

        .form-group label {
            display: block;
            color: #374151;
            margin-bottom: 6px;
            font-size: 14px;
        }

        .form-group input[type="text"],
        .form-group input[type="password"] {
            width: 100%;
            padding: 10px;
            border-radius: 8px;
            border: 1px solid #ccc;
            outline: none;
            font-size: 15px;
            background-color: #f8fafc;
            color: #111827;
        }

        .form-group input:focus {
            border: 1px solid #007bff;
            background-color: #eef2ff;
        }

        .btn-login {
            width: 100%;
            padding: 10px;
            border-radius: 8px;
            background-color: #007bff;
            color: white;
            font-weight: 600;
            border: none;
            cursor: pointer;
            font-size: 16px;
            transition: all 0.3s ease;
        }

        .btn-login:hover {
            background-color: #0056b3;
        }

        .error-msg {
            color: #dc2626;
            font-size: 13px;
        }

        .success-msg {
            color: #16a34a;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-container">
        <div class="login-card">
            <h2>🔐 Login</h2>

            <div class="form-group">
                <label for="TextBox1">Username</label>
                <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" placeholder="Enter username"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                    ControlToValidate="TextBox1" CssClass="error-msg"
                    ErrorMessage="* Username is required"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="TextBox2">Password</label>
                <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                    ControlToValidate="TextBox2" CssClass="error-msg"
                    ErrorMessage="* Password is required"></asp:RequiredFieldValidator>
            </div>

            <asp:Button ID="Button1" runat="server" CssClass="btn-login" Text="Login" OnClick="Button1_Click" />

            <br /><br />
            <asp:Label ID="Label3" runat="server" CssClass="success-msg" Text=""></asp:Label>
        </div>
    </div>
</asp:Content>
