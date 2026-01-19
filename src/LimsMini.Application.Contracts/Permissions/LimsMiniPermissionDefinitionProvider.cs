using LimsMini.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace LimsMini.Permissions;

public class LimsMiniPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(LimsMiniPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(LimsMiniPermissions.MyPermission1, L("Permission:MyPermission1"));
        var patientsPermission = myGroup.AddPermission(LimsMiniPermissions.Patients.Default, L("Permission:Patients"));
        patientsPermission.AddChild(LimsMiniPermissions.Patients.Create, L("Permission:Patients.Create"));
        patientsPermission.AddChild(LimsMiniPermissions.Patients.Update, L("Permission:Patients.Update"));
        patientsPermission.AddChild(LimsMiniPermissions.Patients.Delete, L("Permission:Patients.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<LimsMiniResource>(name);
    }
}
