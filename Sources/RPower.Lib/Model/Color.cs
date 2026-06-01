using System.Runtime.Serialization;

namespace RPower.Lib.Model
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