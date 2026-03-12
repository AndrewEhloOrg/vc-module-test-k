using System.Collections.Generic;
using VirtoCommerce.Platform.Core.Settings;

namespace AndrewEhloOrg.TestK.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Access = "test-k:access";
            public const string Create = "test-k:create";
            public const string Read = "test-k:read";
            public const string Update = "test-k:update";
            public const string Delete = "test-k:delete";

            public static string[] AllPermissions { get; } =
            [
                Access,
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }

    public static class Settings
    {
        public static class General
        {
            public static SettingDescriptor TestKEnabled { get; } = new()
            {
                Name = "TestK.Enabled",
                GroupName = "TestK|General",
                ValueType = SettingValueType.Boolean,
                DefaultValue = false,
            };

            public static IEnumerable<SettingDescriptor> AllGeneralSettings
            {
                get
                {
                    yield return TestKEnabled;
                }
            }
        }

        public static IEnumerable<SettingDescriptor> AllSettings
        {
            get
            {
                return General.AllGeneralSettings;
            }
        }
    }
}
