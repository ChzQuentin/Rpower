using System.Runtime.Serialization;

namespace RPower.Lib.Models
{
    [DataContract]
    public enum Color
    {
        [EnumMember]
        YELLOW,
        [EnumMember]
        RED
    }
}