<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="Bridget.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="pageTitle" style="font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; max-width: 900px; margin: 2rem auto; color: #333;">
        <h1 id="pageTitle" style="font-weight: 700; font-size: 1.5rem; margin-bottom: 1rem; color: #333;">ER24 Contact Numbers</h1>
        
        <nav aria-label="Emergency and International tabs" style="margin-bottom: 1rem;">
            <button aria-selected="true" style="background-color: #d61313; color: #fff; border: none; padding: 0.5rem 1rem; font-weight: 700; cursor: pointer;">Emergencies</button>

        </nav>

        <section style="display: flex; gap: 1rem; margin-bottom: 2rem;">
            <!-- Emergency Contact Centre -->
            <article style="background-color: #f9f7f6; padding: 1rem; flex: 1;">
                <h3 style="font-weight: 700; font-size: 1rem; margin-bottom: 0.5rem; color: #333;">Emergency Contact Centre</h3>
                <p style="margin-top: 0; margin-bottom: 1rem;">National 24-hour Emergency Contact Centre based in Sandton, Johannesburg.</p>
                <p style="color: #d61313; margin: 0.25rem 0; font-weight: 600; display: flex; align-items: center; gap: 0.5rem;">
                    <svg xmlns="http://www.w3.org/2000/svg" fill="none" stroke="#d61313" stroke-width="2" viewBox="0 0 24 24" width="16" height="16" aria-hidden="true" focusable="false">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.44 12.44 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L9 10.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.44 12.44 0 0 0 2.81.7 2 2 0 0 1 1.72 2z"/>
                    </svg>
                    084124
                </p>
                <a href="#" style="color: #d61313; text-decoration: none; font-weight: 600;">Contact</a>
            </article>

          
        </section>

        <section style="background-color: #f9f7f6; padding: 1rem; margin-bottom: 2rem;">
            <h3 style="font-weight: 700; font-size: 1rem; margin-bottom: 0.5rem; color: #333;">Fraud & Ethics</h3>
            <p style="margin-top: 0; margin-bottom: 1rem;">
                If you encounter any conduct that you believe may be unethical or fraudulent please report this to us.
            </p>
            <a href="mailto:" style="color: #d61313; text-decoration: none; font-weight: 600; display: flex; align-items: center; gap: 0.3rem;">
                <svg xmlns="http://www.w3.org/2000/svg" fill="none" stroke="#d61313" stroke-width="2" viewBox="0 0 24 24" width="16" height="16" aria-hidden="true" focusable="false">
                    <path stroke-linecap="round" stroke-linejoin="round" d="M4 4h16v16H4z"/>
                    <polyline points="22,6 12,13 2,6" stroke-linecap="round" stroke-linejoin="round"/>
                </svg>
                Email
            </a>
        </section>

        <section style="display: flex; gap: 1rem;">
            <!-- Ethics line South Africa -->
            <article style="background-color: #f9f7f6; padding: 1rem; flex: 1;">
                <h4 style="font-weight: 700; margin-bottom: 0.5rem; font-size: 1rem;">Ethics line (South Africa)</h4>
                <p style="color: #d61313; margin: 0; font-weight: 600; display: flex; align-items: center; gap: 0.5rem;">
                    <svg xmlns="http://www.w3.org/2000/svg" fill="none" stroke="#d61313" stroke-width="2" viewBox="0 0 24 24" width="16" height="16" aria-hidden="true" focusable="false">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.44 12.44 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L9 10.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.44 12.44 0 0 0 2.81.7 2 2 0 0 1 1.72 2z"/>
                    </svg>
                    0800 005 316
                </p>
            </article>

            

           
        </section>
    </main>
</asp:Content>
