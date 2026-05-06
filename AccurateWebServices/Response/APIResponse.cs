using System;

namespace PSoft_API.Response
{
    [Serializable]
    public class ApiResponse
    {
        public string Module { get; set; }
        public bool Status { get; set; }
        public string MessageDescription { get; set; }
        public object Data { get; set; }
    }
}