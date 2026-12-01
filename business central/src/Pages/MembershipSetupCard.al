page 50212 "Membership Setup Card"
{
    PageType = Card;
    Caption = 'Membership Setup';
    SourceTable = "Club Membership Setup";
    UsageCategory = Administration;
    ApplicationArea = All;

    layout
    {
        area(Content)
        {
            group(General)
            {
                // Mask the passcode on screen.
                field("Membership Passcode"; Rec."Membership Passcode")
                {
                    ApplicationArea = All;
                    ExtendedDatatype = Masked;
                }
                field("Membership Enabled"; Rec."Membership Enabled")
                {
                    ApplicationArea = All;
                }
            }
        }
    }

    trigger OnOpenPage()
    begin
        // Create the single setup row the first time an administrator opens the page.
        if not Rec.Get('SETUP') then begin
            Rec.Init();
            Rec."Primary Key" := 'SETUP';
            Rec."Membership Enabled" := true;
            Rec.Insert();
        end;
    end;
}