<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="GadgetHubClient.Authentication.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  
    <title>GadgetHub - Login</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #6ee3f4; /* Matching light blue background */
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        .container {
            display: flex;
            width: 750px;
            border-radius: 8px;
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
            overflow: hidden;
        }

        .info-section {
            width: 40%;
            background-color: #2b6cb0; /* Matching deep blue */
            color: white;
            padding: 30px;
            display: flex;
            flex-direction: column;
            justify-content: center;
        }

        .info-section h2 {
            font-size: 20px;
            margin-bottom: 15px;
        }

        .info-section p {
            font-size: 14px;
            line-height: 1.6;
        }

        .info-section button {
            margin-top: 20px;
            padding: 10px;
            background-color: white;
            color: #2b6cb0;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-weight: bold;
        }

        .login-section {
            width: 60%;
            background-color: white;
            padding: 40px 30px;
        }

        .login-section h2 {
            color: #2b6cb0;
            text-align: center;
            margin-bottom: 25px;
        }
        /* Error Message Styling */
.login-message {
    padding: 15px;
    margin-bottom: 20px;
    border-radius: 4px;
    display: none; /* Hidden by default */
    font-size: 14px;
}

.error-message {
    display: block;
    background-color: #FFEBEE;
    border-left: 4px solid #F44336;
    color: #D32F2F;
    padding: 12px 15px;
    margin-bottom: 20px;
}


        .form-group label {
            color: #2b6cb0;
            font-weight: bold;
            display: block;
            margin-bottom: 5px;
        }

        input[type="text"],
        input[type="password"] {
            width: 100%;
            padding: 10px;
            margin: 6px 0 16px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
        }

        .login-btn {
            width: 100%;
            background-color: #2b6cb0;
            color: white;
            padding: 12px;
            border: none;
            border-radius: 4px;
            font-size: 16px;
            cursor: pointer;
            margin-top: 10px;
        }

        .login-btn:hover {
            background-color: #204e8a;
        }

        .register-link {
            text-align: center;
            margin-top: 20px;
            color: #2b6cb0;
        }

        .register-link a {
            color: #2b6cb0;
            font-weight: bold;
            text-decoration: none;
        }

        .register-link a:hover {
            text-decoration: underline;
        }

        .error-message {
            color: red;
            font-size: 13px;
            margin-top: -10px;
            margin-bottom: 15px;
        }
        .password-actions {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin: 10px 0 20px;
        }
        
        .forgot-password {
            color: #2b6cb0;
            font-size: 13px;
            text-decoration: none;
        }
        
        .forgot-password:hover {
            text-decoration: underline;
        }
        .password-input-container {
    position: relative;
    width: 100%;
}

.password-field {
    width: 100%;
    padding: 10px;
    padding-right: 40px; /* Space for the eye icon */
    margin: 6px 0 16px;
    border: 1px solid #ccc;
    border-radius: 4px;
    box-sizing: border-box;
}

.toggle-password {
    position: absolute;
    right: 10px;
    top: 35px;
    transform: translateY(-50%);
    cursor: pointer;
    user-select: none;
}

.eye-icon {
    font-size: 18px;
}
.success-message {
    color: #4CAF50; /* Green */
    font-weight: bold;
    padding: 10px;
    margin: 10px 0;
    background-color: #e8f5e9;
    border: 1px solid #a5d6a7;
    border-radius: 4px;
    display: block;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <!-- Left Info Section -->
            <div class="info-section">
                <h2>WELCOME BACK TO GADGET HUB!</h2>
                <p>Continue your tech journey with GadgetHub. Access your personalized dashboard, track orders, and discover new gadgets tailored just for you.</p>
                <button type="button" onclick="window.location.href='Register.aspx'">CREATE ACCOUNT</button>
            </div>
            

          <!-- Right Login Section -->
<div class="login-section">
    <h2>LOGIN TO YOUR ACCOUNT</h2>
     <!-- Error Message Display Area -->
    <div class="login-message" id="errorMessage" runat="server" visible="false">
        <asp:Literal ID="litErrorMessage" runat="server"></asp:Literal>
    </div>
    
    <div class="form-group">
        <label for="txtUsername">Username</label>
        <asp:TextBox ID="txtUsername" runat="server" placeholder="Enter your username"></asp:TextBox>
    </div>

    <div class="form-group">
        <label for="txtPassword">Password</label>
        <div class="password-input-container">
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" 
                placeholder="Enter your password" CssClass="password-field"></asp:TextBox>
           <span class="toggle-password" onclick="togglePasswordVisibility()">
                <i class="eye-icon">👁️</i> <!-- Or use a font-awesome icon -->
            </span>

        </div>
        
        <!-- New Forgot Password Section -->
        <div class="password-actions">
            <div class="remember-me">
                <asp:CheckBox ID="chkRemember" runat="server" />
                <label for="chkRemember">Remember me</label>
            </div>
            <a href="ForgotPassword.aspx" class="forgot-password">Forgot password?</a>
        </div>
    </div>

    <asp:Button ID="btnLogin" runat="server" Text="LOGIN" CssClass="login-btn" OnClick="btnLogin_Click1" />
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
    <asp:Label ID="lblSuccess" runat="server" CssClass="success-message" Visible="false" />

    
    

    <div class="register-link">
        Don't have an account? <a href="Register.aspx">Register here</a>
    </div>
</div>
    </form>
    <script>
        function togglePasswordVisibility() {
            const passwordField = document.querySelector('.password-field');
            const eyeIcon = document.querySelector('.eye-icon');

            if (passwordField.type === 'password') {
                passwordField.type = 'text';
                eyeIcon.textContent = '👁️'; // Or alternative "hide" icon
            } else {
                passwordField.type = 'password';
                eyeIcon.textContent = '👁️';
            }
        }
       
    </script>
</body>
</html>