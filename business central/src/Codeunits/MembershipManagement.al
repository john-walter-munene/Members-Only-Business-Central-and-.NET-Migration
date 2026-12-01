codeunit 50211 "Membership Management"
{
    // Create a new member in the Pending state. Never grant membership here.
    procedure RegisterMember(var ClubMember: Record "Club Member")
    begin
        // Require the Identity link and an email before inserting.
        ClubMember.TestField("Member No.");
        ClubMember.TestField("Identity User ID");
        ClubMember.TestField(Email);

        // Business rules: every new member starts as Pending and is not an admin.
        ClubMember."Membership Status" := ClubMember."Membership Status"::Pending;
        ClubMember."Is Administrator" := false;
        ClubMember."Registration Date" := CurrentDateTime();
        ClubMember."Last Modified Date" := CurrentDateTime();

        // Insert the record. The trigger that called this procedure skips its own insert.
        ClubMember.Insert(true);
    end;

    // Move a Pending member to Member when the passcode matches the setup.
    procedure ActivateMembership(IdentityUserId: Text[450]; Passcode: Text[100])
    var
        ClubMember: Record "Club Member";
        MembershipSetup: Record "Club Membership Setup";
    begin
        // Stop if the setup row is missing or joining is closed.
        if not MembershipSetup.Get('SETUP') then
            Error('Membership setup is missing.');
        if not MembershipSetup."Membership Enabled" then
            Error('Membership joining is currently closed.');

        // Find the member by the Identity link, never by a Member No. from the client.
        ClubMember.SetRange("Identity User ID", IdentityUserId);
        if not ClubMember.FindFirst() then
            Error('Member not found.');

        // Only pending members can activate. Suspended and existing members are rejected.
        if ClubMember."Membership Status" <> ClubMember."Membership Status"::Pending then
            Error('Only pending members can activate membership.');

        // Compare trimmed, lowercase values, like the original Node app.
        if NormalizePasscode(MembershipSetup."Membership Passcode") <> NormalizePasscode(Passcode) then
            Error('Invalid membership passcode.');

        // All checks passed, so activate the member.
        ClubMember."Membership Status" := ClubMember."Membership Status"::Member;
        ClubMember."Last Modified Date" := CurrentDateTime();
        ClubMember.Modify(true);
    end;

    // Trim and lowercase a passcode before comparing it.
    local procedure NormalizePasscode(Value: Text): Text
    begin
        exit(LowerCase(DelChr(Value, '<>', ' ')));
    end;
}