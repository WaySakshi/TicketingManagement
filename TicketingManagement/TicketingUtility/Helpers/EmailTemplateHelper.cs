namespace TicketingUtility.Helpers
{
    public static class EmailTemplateHelper
    {
        public static string CustomerTicketCreated(
            string customerName,
            string ticketNo,
            string description,
            string complainType,
            string createdDate,
            string tenantName
        )
        {
            return $@"
        <div style='font-family: Arial, Helvetica, sans-serif; font-size:14px; color:#000;'>

            <p><b>Subject:</b> New Ticket Created – ({ticketNo})</p>

            <p>Dear {customerName},</p>

            <p>
                Thank you for contacting us. This email is to confirm that we have successfully
                received your ticket. Our team is currently reviewing the details, and we will
                get back to you shortly with an update.
            </p>

            <p><b>Ticket Details :</b></p>

            <ul>
                <li><b>Ticket No:</b> {ticketNo}</li>
                <li><b>Description:</b> {description}</li>
                <li><b>Complain Type:</b> {complainType}</li>
                <li><b>Created On:</b> {createdDate}</li>
            </ul>

            <br/>

            <p>
                Regards,<br/>
                <b>{tenantName} Support Team</b>
            </p>

            <p>
                <a href='https://ticket.wspl.co/{tenantName}' target='_blank'>
                    ticketing.wspl.co/{tenantName}
                </a>
            </p>

        </div>";
        }


        public static string AdminTicketCreated(
    string customerName,
    string ticketNo,
    string description,
    string complainType,
    string createdDate,
    string tenantName
)
        {
            return $@"
        <div style='font-family: Arial, Helvetica, sans-serif; font-size:14px; color:#000;'>

            <p><b>Subject:</b> New Ticket Created – ({ticketNo})</p>

            <p>Dear Admin,</p>

            <p>
                A new complaint ticket has been created and requires your attention.
                Please review the details below and assign the ticket accordingly.
            </p>

            <p><b>Ticket Details :</b></p>

            <ul>
                <li><b>Ticket No:</b> {ticketNo}</li>
                <li><b>Customer Name:</b> {customerName}</li>
                <li><b>Description:</b> {description}</li>
                <li><b>Complain Type:</b> {complainType}</li>
                <li><b>Created On:</b> {createdDate}</li>
            </ul>

            <br/>

            <p>
                Regards,<br/>
                <b>{tenantName} Support System</b>
            </p>

            <p>
                <a href='https://ticket.wspl.co/{tenantName}' target='_blank'>
                    ticketing.wspl.co/{tenantName}
                </a>
            </p>

        </div>";
        }

        public static string EngineerTicketAssigned(
        string engineerName,
        string ticketNo,
        string customerName,
        string description,
        string complainType,
        string createdDate,
        string assignedBy,         
        string tenantName,
        string ticketUrl = null    
    )
        {
            // If no specific URL provided, fall back to general login link
            string loginLink = ticketUrl ?? $"https://ticket.wspl.co/{tenantName}";

            return $@"
        <div style='font-family: Arial, Helvetica, sans-serif; font-size:14px; color:#000;'>
            <p><b>Subject:</b> Ticket Assigned to You – ({ticketNo})</p>
    
            <p>Dear {engineerName},</p>
    
            <p>
                You have been assigned a new support ticket. Please review the details below and take the necessary action at your earliest convenience.
            </p>
    
            <p><b>Ticket Details:</b></p>
            <ul>
                <li><b>Ticket No:</b> {ticketNo}</li>
                <li><b>Customer Name:</b> {customerName}</li>
                <li><b>Description:</b> {description}</li>
                <li><b>Complaint Type:</b> {complainType}</li>
                <li><b>Created On:</b> {createdDate}</li>
                <li><b>Assigned By:</b> {assignedBy}</li>
            </ul>
    
            <p>
                Please log in to the ticketing system to view full details, update status, add replies, or attach relevant documents.
            </p>
    
            <p style='text-align: center;'>
                <a href='{loginLink}' 
                   style='background-color: #0066cc; color: white; padding: 12px 24px; text-decoration: none; border-radius: 4px; font-weight: bold;'
                   target='_blank'>
                    View Ticket in System
                </a>
            </p>
    
            <br/>
            <p>
                Regards,<br/>
                <b>{tenantName} Support Team</b>
            </p>
    
            <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;'/>
    
            <p style='font-size:12px; color:#666;'>
                This is an automated notification from the {tenantName} Ticketing System.<br/>
                Please do not reply directly to this email.
            </p>
        </div>";
        }

    }

}
