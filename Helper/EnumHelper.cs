using System.Runtime.Serialization;

namespace DuyBranch.Helper
{
    public static class EnumHelper
    {
        public static string GetEnumMemberValue(Enum enumValue)
        {
            var type = enumValue.GetType();
            var memberInfo = type.GetMember(enumValue.ToString());
            var attributes = memberInfo[0].GetCustomAttributes(typeof(EnumMemberAttribute), false);
            return attributes.Length > 0 ? ((EnumMemberAttribute)attributes[0]).Value! : enumValue.ToString();
        }
    }
}
