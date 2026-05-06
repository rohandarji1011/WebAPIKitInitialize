using System;

namespace PSoft_API.Audit
{
    [Serializable]
    public class Audit_Mst
    {
        public string Descriptions { get; set; }
        public string Old_Value { get; set; }
        public string New_Value { get; set; }
        public string Unit { get; set; }
        public string User_Name { get; set; }
        public string User_Group { get; set; }
        public string Remark { get; set; }
        public string Cycle_Name { get; set; }
        public string Check_Sum { get; set; }
        public string Validity { get; set; }
    }
}