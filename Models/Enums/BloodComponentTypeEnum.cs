using System.Runtime.Serialization;

namespace DuyBranch.Models.Enums
{
    public enum BloodComponentTypeEnum
    {
        [EnumMember(Value = "Whole Blood")]
        WholeBlood,

        [EnumMember(Value = "Red Blood Cells")]
        RedBloodCells,

        [EnumMember(Value = "Plasma")]
        Plasma,

        [EnumMember(Value = "Platelets")]
        Platelets
    }

}
