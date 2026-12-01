table 50203 "Club Activation Buffer"
{
    Caption = 'Club Activation Buffer';
    TableType = Temporary;
    DataClassification = SystemMetadata;

    fields
    {
        // Temporary primary key. The API uses SystemId, so this stays at zero.
        field(1; "Entry No."; Integer)
        {
            Caption = 'Entry No.';
        }

        // Identity link sent by the .NET app. Same length as Club Member.
        field(2; "Identity User ID"; Text[450])
        {
            Caption = 'Identity User ID';
        }

        // Passcode the member typed.
        field(3; Passcode; Text[100])
        {
            Caption = 'Passcode';
        }
    }

    keys
    {
        key(PK; "Entry No.")
        {
            Clustered = true;
        }
    }
}