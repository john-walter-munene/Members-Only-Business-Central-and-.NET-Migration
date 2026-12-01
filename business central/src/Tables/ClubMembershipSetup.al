table 50202 "Club Membership Setup"
{
    Caption = 'Club Membership Setup';
    DataClassification = CustomerContent;

    fields
    {
        // Single-row setup table. The only row uses the key SETUP.
        field(1; "Primary Key"; Code[10])
        {
            Caption = 'Primary Key';
            DataClassification = SystemMetadata;
        }

        // Plain text for this learning step only. Production should store a salted hash.
        field(2; "Membership Passcode"; Text[100])
        {
            Caption = 'Membership Passcode';
            DataClassification = CustomerContent;
        }

        // Lets an administrator close joining without changing the passcode.
        field(3; "Membership Enabled"; Boolean)
        {
            Caption = 'Membership Enabled';
            DataClassification = CustomerContent;
        }
    }

    keys
    {
        // Primary key on the setup key.
        key(PK; "Primary Key")
        {
            Clustered = true;
        }
    }
}