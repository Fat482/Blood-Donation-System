using System.Runtime.Serialization;

namespace DuyBranch.Helper
{
    public static class EnumHelper
    {
        public static string GetEnumMemberValue<TEnum>(TEnum value) where TEnum : Enum
        {
            return typeof(TEnum)
                .GetMember(value.ToString())
                .FirstOrDefault()?
                .GetCustomAttributes(typeof(EnumMemberAttribute), false)
                is EnumMemberAttribute[] attrs && attrs.Length > 0
                ? attrs[0].Value ?? value.ToString()
                : value.ToString();
        }
    }
}
