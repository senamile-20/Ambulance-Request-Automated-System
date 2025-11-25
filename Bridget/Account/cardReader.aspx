<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="cardReader.aspx.cs" Inherits="Bridget.Account.cardReader" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Secure Payment | Bridget</title>
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
            background-color: #fafafa;
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
        }

        .payment-container {
            background-color: #fff;
            width: 420px;
            border-radius: 10px;
            box-shadow: 0 6px 20px rgba(0, 0, 0, 0.15);
            padding: 30px 35px;
        }

        .payment-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
        }

        .payment-header h2 {
            color: #D32F2F;
            font-size: 20px;
            margin: 0;
        }

        .amount-due {
            background-color: #D32F2F;
            color: #fff;
            padding: 8px 16px;
            border-radius: 5px;
            font-weight: bold;
        }

        .card-logos img {
            height: 25px;
            margin-left: 6px;
            opacity: 0.9;
        }

        label {
            display: block;
            font-size: 13px;
            color: #555;
            margin-bottom: 6px;
        }

        input[type="text"], input[type="password"], select {
            width: 100%;
            padding: 10px 12px;
            border: 1px solid #ddd;
            border-radius: 6px;
            font-size: 14px;
            outline: none;
            transition: border 0.2s ease;
        }

        input[type="text"]:focus, input[type="password"]:focus {
            border-color: #D32F2F;
        }

        .expiry-cvv {
            display: flex;
            gap: 10px;
        }

        .expiry-cvv .form-group {
            flex: 1;
        }

        .checkbox-container {
            display: flex;
            align-items: center;
            margin-top: 10px;
        }

        .checkbox-container input {
            margin-right: 8px;
        }

        .action-buttons {
            display: flex;
            justify-content: space-between;
            margin-top: 25px;
        }

        .btn {
            border: none;
            border-radius: 6px;
            font-size: 15px;
            padding: 10px 20px;
            cursor: pointer;
            transition: 0.3s;
        }

        .btn-primary {
            background-color: #D32F2F;
            color: #fff;
        }

        .btn-primary:hover {
            background-color: #b71c1c;
        }

        .btn-secondary {
            background-color: #eee;
            color: #333;
        }

        .btn-secondary:hover {
            background-color: #ddd;
        }

        .or-divider {
            text-align: center;
            margin: 25px 0;
            color: #999;
            position: relative;
        }

        .or-divider::before,
        .or-divider::after {
            content: "";
            position: absolute;
            width: 40%;
            height: 1px;
            background-color: #ddd;
            top: 50%;
            transform: translateY(-50%);
        }

        .or-divider::before {
            left: 0;
        }

        .or-divider::after {
            right: 0;
        }

        .paypal-button {
            background-color: #0070ba;
            color: white;
            width: 100%;
            padding: 12px;
            border-radius: 6px;
            border: none;
            font-size: 15px;
            cursor: pointer;
        }

        .paypal-button:hover {
            background-color: #005c9a;
        }

        /* Bigger Pay Button */
    .pay-btn {
        width: 100%;
        padding: 16px;
        font-size: 18px;
        border-radius: 8px;
        background-color: #D32F2F;
        color: #fff;
        border: none;
        cursor: pointer;
        transition: 0.3s;
    }
    .pay-btn:hover {
        background-color: #b71c1c;
    }
    .pay-btn:active {
        background-color: #1976D2; /* Blue when clicked */
    }

    /* Modal Base Styles */
    .modal {
        display: none;
        position: fixed;
        z-index: 9999;
        left: 0;
        top: 0;
        width: 100%;
        height: 100%;
        background: rgba(0,0,0,0.6);
        justify-content: center;
        align-items: center;
    }

    /* Modal Content */
    .modal-content {
        background: white;
        padding: 25px 35px;
        border-radius: 10px;
        text-align: center;
        box-shadow: 0 4px 10px rgba(0,0,0,0.2);
        animation: popUp 0.3s ease;
    }
    @keyframes popUp {
        from { transform: scale(0.8); opacity: 0; }
        to { transform: scale(1); opacity: 1; }
    }

    .modal-buttons {
        margin-top: 20px;
        display: flex;
        justify-content: space-around;
    }

    .btn-confirm {
        background-color: #1976D2;
        color: white;
        border: none;
        padding: 10px 25px;
        border-radius: 5px;
        cursor: pointer;
        font-size: 15px;
    }
    .btn-confirm:hover {
        background-color: #115293;
    }

    .btn-cancel {
        background-color: #ddd;
        color: #333;
        border: none;
        padding: 10px 25px;
        border-radius: 5px;
        cursor: pointer;
        font-size: 15px;
    }
    .btn-cancel:hover {
        background-color: #bbb;
    }

    /* Success Modal */
    .modal-content.success {
        border-top: 6px solid #4CAF50;
    }

    .checkmark {
        font-size: 50px;
        color: #4CAF50;
        margin-bottom: 10px;
    }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="payment-container">
            <div class="payment-header">
                <h2>Secure Payment</h2>
                <div class="amount-due">
                    R <asp:Label ID="lblAmountDue" runat="server" Text="0.00"></asp:Label>
                </div>
            </div>


            <div class="card-logos">
                <img src="https://upload.wikimedia.org/wikipedia/commons/0/04/Mastercard-logo.png" alt="Mastercard" />
  
            </div>

            <div class="form-group" style="margin-top:15px;">
                <label for="cardHolder">Card Holder Name</label>
                <input type="text" id="cardHolder" name="cardHolder" placeholder="John Doe" required />
            </div>

            <div class="form-group">
                <label for="cardNumber">Card Number</label>
                <input type="text" id="cardNumber" name="cardNumber" placeholder="1234 5678 9012 3456" maxlength="19" required />
            </div>

            <div class="expiry-cvv">
                <div class="form-group">
                    <label for="expDate">Expiry Date (MM/YY)</label>
                    <input type="text" id="expDate" name="expDate" placeholder="MM/YY" required />
                </div>
                <div class="form-group">
                    <label for="cvv">CVV</label>
                    <input type="password" id="cvv" name="cvv" placeholder="123" maxlength="3" required />
                </div>
            </div>

            <div class="checkbox-container">
                <input type="checkbox" id="saveCard" />
                <label for="saveCard">Securely store my card for future purchases</label>
            </div>

          

            <button type="button" class="btn btn-primary pay-btn" onclick="showConfirmation()">Pay</button>

            <!-- CONFIRMATION MODAL -->
            <div id="confirmModal" class="modal">
            <div class="modal-content">
                <h3>Confirm Payment</h3>
                <p>Are you sure you want to pay R<span id="confirmAmount"><asp:Label ID="lblAmountConfirm" runat="server" Text="0.00"></asp:Label></span>?</p>
                <div class="modal-buttons">
                    <button type="button" class="btn btn-confirm" onclick="startPayment()">Confirm</button>

                  <button type="button" class="btn btn-cancel" onclick="closeModal()">Cancel</button>

                </div>
            </div>
            </div>

            <!-- LOADING / REDIRECT MESSAGE -->
            <div id="redirectMessage" class="modal">
            <div class="modal-content">
                <h3>Redirecting...</h3>
                <p>Please wait while we process your payment.</p>
            </div>
            </div>

            <!-- SUCCESS MODAL -->
            <div id="successModal" class="modal">
            <div class="modal-content success">
                <div class="checkmark">&#10004;</div>
                <h3>Payment Successful!</h3>
                <button type="button" class="btn btn-confirm" onclick="goHome()">OK</button>

            </div>
            </div>

    </form>

          <script>
              function showConfirmation() {
                  // Get values
                  const cardHolder = document.getElementById("cardHolder").value.trim();
                  const cardNumber = document.getElementById("cardNumber").value.replace(/\s+/g, '');
                  const expDate = document.getElementById("expDate").value.trim();
                  const cvv = document.getElementById("cvv").value.trim();

                  // Validation flags
                  let errorMsg = "";

                  // Card holder
                  if (cardHolder.length < 2) {
                      errorMsg += "- Card holder name is too short.\n";
                  }

                  // Card number: only digits, 16 numbers
                  if (!/^\d{16}$/.test(cardNumber)) {
                      errorMsg += "- Card number must be 16 digits.\n";
                  }

                  // Expiry MM/YY
                  if (!/^(0[1-9]|1[0-2])\/\d{2}$/.test(expDate)) {
                      errorMsg += "- Expiry date must be in MM/YY format.\n";
                  }

                  // CVV: exactly 3 digits
                  if (!/^\d{3}$/.test(cvv)) {
                      errorMsg += "- CVV must be 3 digits.\n";
                  }

                  if (errorMsg) {
                      alert("Please correct the following:\n" + errorMsg);
                      return; // Stop showing modal
                  }

                  // Show confirmation modal if all validations pass
                  document.getElementById("confirmModal").style.display = "flex";
              }

              // Cancel button closes modal
              function closeModal() {
                  document.getElementById("confirmModal").style.display = "none";
                  document.getElementById("redirectMessage").style.display = "none";
                  document.getElementById("successModal").style.display = "none";
              }

              // Payment simulation
              function startPayment() {
                  document.getElementById("confirmModal").style.display = "none";
                  document.getElementById("redirectMessage").style.display = "flex";

                  // Simulate delay (10s here, change to 30000 for 30s)
                  setTimeout(() => {
                      document.getElementById("redirectMessage").style.display = "none";
                      document.getElementById("successModal").style.display = "flex";
                  }, 10000);
              }

              function goHome() {
                  window.location.href = "/Default.aspx"; 
              }
          </script>


</body>


</html>

