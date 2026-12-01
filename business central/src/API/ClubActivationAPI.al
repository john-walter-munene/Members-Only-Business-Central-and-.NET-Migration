page 50213 "Club Activation API"
{
    PageType = API;
    Caption = 'Club Activation API';
    APIPublisher = 'membersonly';
    APIGroup = 'club';
    APIVersion = 'v1.0';
    EntityName = 'clubActivation';
    EntitySetName = 'clubActivations';
    SourceTable = "Club Activation Buffer";
    SourceTableTemporary = true;

    // Let the trigger run so the codeunit applies the rules.
    DelayedInsert = true;
    ODataKeyFields = SystemId;
    InsertAllowed = true;
    ModifyAllowed = false;
    DeleteAllowed = false;

    layout
    {
        area(Content)
        {
            repeater(Group)
            {
                field(id; Rec.SystemId) { Caption = 'Id'; Editable = false; }
                field(identityUserId; Rec."Identity User ID") { Caption = 'Identity User ID'; }
                field(passcode; Rec.Passcode) { Caption = 'Passcode'; }
            }
        }
    }

    trigger OnInsertRecord(BelowxRec: Boolean): Boolean
    var
        MembershipMgt: Codeunit "Membership Management";
    begin
        // Hand the request to the codeunit, which owns the activation rules.
        MembershipMgt.ActivateMembership(Rec."Identity User ID", Rec.Passcode);

        // Return false because the buffer is temporary and must not be inserted.
        exit(false);
    end;
}