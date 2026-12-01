permissionset 50220 "Members Integration"
{
    Caption = 'Members Integration';
    Assignable = true;

    Permissions =
        tabledata "Club Member" = RIMD,
        tabledata "Club Membership Setup" = R,
        tabledata "Club Activation Buffer" = RIMD,
        codeunit "Membership Management" = X,
        page "Club Members API" = X,
        page "Club Activation API" = X;
}
