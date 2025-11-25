<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="Bridget.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title" style="font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; color: #444;">
        <h2 id="title" style="font-weight: 700; font-size: 1.75rem; margin-bottom: 1rem;">About ER24</h2>
        <section style="margin-bottom: 2rem;">
            <h3 style="font-weight: 700; font-size: 1.25rem; margin-bottom: 1rem;">A leading private emergency medical service</h3>
            <p style="line-height: 1.6; margin-bottom: 1rem;">
                ER24 serves as one of South Africa's leading private emergency medical services, operating across 59 strategic locations nationwide. Offering fast and effective emergency responses and pre-hospital care, we collaborate with both public and private hospitals to ensure the highest standard of patient care.
            </p>
            <p style="line-height: 1.6; margin-bottom: 2rem;">
                ER24, an 100% subsidiary of 
                <strong><a href="#" style="color: #c0392b; text-decoration:none;">Mediclinic Southern Africa <sup>↗</sup></a></strong>, represents the South African division of Mediclinic Group. Accredited by the 
                <strong><a href="#" style="color: #c0392b; text-decoration:none;">Board of Healthcare Funders <sup>↗</sup></a></strong> (BHF) and the 
                <strong><a href="#" style="color: #c0392b; text-decoration:none;">Health Professions Council of South Africa <sup>↗</sup></a></strong> (HPCSA), we're recognised as an 
                <strong>Advanced Life Support ambulance provider</strong>. With a comprehensive suite of services – from aeromedical evacuations and medical concierge to case management, international patient care, and more – ER24 is Africa's preferred comprehensive medical services provider.
            </p>
        </section>

        <section style="display: grid; grid-template-columns: repeat(3, 1fr); gap: 1rem;">
            

            <!-- Clock Icon -->
            <div style="background: #fceaea; padding: 1.5rem; display: flex; align-items: center; gap: 1rem;">
                <svg xmlns="http://www.w3.org/2000/svg" fill="none" stroke="#c0392b" stroke-width="2" viewBox="0 0 24 24" width="40" height="40">
                    <circle cx="12" cy="12" r="10" stroke-linecap="round" stroke-linejoin="round"/>
                    <polyline points="12 6 12 12 16 14" stroke-linecap="round" stroke-linejoin="round"/>
                </svg>
                <div>
                    <h4 style="margin: 0; font-weight: 700; font-size: 1.5rem; color: #444;">24/7</h4>
                    <p style="margin: 0; font-size: 0.85rem; color: #333;">Available 24-hours per day</p>
                </div>
            </div>

           

           

            <!-- Nurse Icon -->
            <div style="background: #fceaea; padding: 1.5rem; display: flex; align-items: center; gap: 1rem;">
                <svg xmlns="http://www.w3.org/2000/svg" fill="none" stroke="#c0392b" stroke-width="2" viewBox="0 0 24 24" width="40" height="40">
                    <circle cx="12" cy="7" r="4" stroke-linecap="round" stroke-linejoin="round"/>
                    <path d="M5 21v-2a4 4 0 0 1 8 0v2" stroke-linecap="round" stroke-linejoin="round"/>
                    <path d="M12 11v5" stroke-linecap="round" stroke-linejoin="round"/>
                    <path d="M9 18h6" stroke-linecap="round" stroke-linejoin="round"/>
                </svg>
                <div>
                    <h4 style="margin: 0; font-weight: 700; font-size: 1.5rem; color: #444;">+50</h4>
                    <p style="margin: 0; font-size: 0.85rem; color: #333;">Emergency Personnel</p>
                </div>
            </div>

            <!-- Ambulance Icon -->
            <div style="background: #fceaea; padding: 1.5rem; display: flex; align-items: center; gap: 1rem;">
                <svg xmlns="http://www.w3.org/2000/svg" fill="none" stroke="#c0392b" stroke-width="2" viewBox="0 0 24 24" width="40" height="40">
                    <rect x="1" y="10" width="15" height="7" rx="2" ry="2" stroke-linejoin="round"/>
                    <path d="M16 10v-3h5v3" stroke-linecap="round" stroke-linejoin="round"/>
                    <circle cx="5.5" cy="18.5" r="2.5"/>
                    <circle cx="18.5" cy="18.5" r="2.5"/>
                    <path d="M16 14h4" stroke-linecap="round" stroke-linejoin="round"/>
                    <path d="M19 10v4" stroke-linecap="round" stroke-linejoin="round"/>
                    <path d="M11 14h1" stroke-linecap="round" stroke-linejoin="round"/>
                </svg>
                <div>
                    <h4 style="margin: 0; font-weight: 700; font-size: 1.5rem; color: #444;">+10</h4>
                    <p style="margin: 0; font-size: 0.85rem; color: #333;">Emergency Vehicles</p>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
