//using System.Net.Http;
//using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PSoft_API.Audit;
using PSoft_API.LoginModule;
using PSoft_API.Response;
using PSoft_API.TimeSynchronisation;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;


namespace PSoft_API
{

    [WebService(Namespace = "http://accwebproj.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]

    public class WebService1 : System.Web.Services.WebService
    {

        #region Initialize Settings

        #endregion  

        #region Test API For Beginner
        [WebMethod]
        public string Test_API()
        {
            return "Hello.. PSoft API";
        }
        #endregion

        #region For Audit Inserting Data
        //http://localhost:53305/WebService1.asmx/Aduit?token=PSoft@321&myjson={"Descriptions": "Change Cycle No","Old_Value": "5","New_Value": "10","Unit": "","User_Name": "PSOFT","User_Group": "PSOFT","Remark": "REMARK = e","Cycle_Name": "NULL","Check_Sum": "NULL","Validity": "NULL"}
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string Aduit(string token, string myjson)
        {
            int recno = 0; string Error = "";
            if (token == "PSoft@321")
            {
                string query = "INSERT INTO [AUDIT MASTER] (DateTime, Description, [Old Value], [New Value],Unit, UserName, UserGroup, Remarks, [Cycle Name], [CheckSum], Validity)  " +
                     "VALUES " +
                     "(GETDATE(), @Description, @old_value, @new_value, 'Unit', 'UserName', 'UserGroup', 'Remarks', NULL, NULL, NULL)";

                Audit_Mst mydata = JsonConvert.DeserializeObject<Audit_Mst>(myjson);

                try
                {
                    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["Sql_Con"].ConnectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.CommandType = CommandType.Text;
                            command.Parameters.AddWithValue("@Description", mydata.Descriptions);
                            command.Parameters.AddWithValue("@old_value", mydata.Old_Value);
                            command.Parameters.AddWithValue("@new_value", mydata.New_Value);
                            command.Parameters.AddWithValue("@unit", mydata.Unit);
                            command.Parameters.AddWithValue("@User_Name", mydata.User_Name);
                            command.Parameters.AddWithValue("@User_Group", mydata.User_Group);
                            command.Parameters.AddWithValue("@Remark", mydata.Remark);
                            command.Parameters.AddWithValue("@CycleName", mydata.Cycle_Name);
                            command.Parameters.AddWithValue("@Check_Sum", mydata.Check_Sum);
                            command.Parameters.AddWithValue("@Validity", mydata.Validity);
                            int i = command.ExecuteNonQuery();
                            recno = +i;
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Error = ex.Message.ToString();
                }

                if (recno >= 1)
                {
                    //Msg classdemo = new Msg();
                    //List<Msg> msg = new List<Msg>();
                    //classdemo = new Msg();
                    //classdemo.Message = "Saved";
                    //msg.Add(classdemo);
                    //return new JavaScriptSerializer().Serialize(msg);

                    var response = new
                    {
                        Status = "Saved",
                        //Data = mydata
                    };

                    Context.Response.Clear();
                    Context.Response.ContentType = "application/json";
                    Context.Response.Write(new JavaScriptSerializer().Serialize(response));
                    Context.Response.End();

                    return null;

                }
                else
                {
                    //Msg classdemo = new Msg();
                    //List<Msg> msg = new List<Msg>();
                    //classdemo = new Msg();
                    //classdemo.Message = Error.ToString();
                    //msg.Add(classdemo);
                    //return new JavaScriptSerializer().Serialize(msg);


                    var response = new
                    {
                        Status = Error.ToString(),
                        //Data = mydata
                    };

                    Context.Response.Clear();
                    Context.Response.ContentType = "application/json";
                    Context.Response.Write(new JavaScriptSerializer().Serialize(response));
                    Context.Response.End();

                    return null;

                }
            }
            else
            {
                //Msg classdemo = new Msg();
                //List<Msg> msg = new List<Msg>();
                //classdemo = new Msg();
                //classdemo.Message = "Invalid Token and Json format.";
                //msg.Add(classdemo);
                //return new JavaScriptSerializer().Serialize(msg);
                var response = new
                {
                    Status = "Invalid Token and Json format.",
                    //Data = mydata
                };

                Context.Response.Clear();
                Context.Response.ContentType = "application/json";
                Context.Response.Write(new JavaScriptSerializer().Serialize(response));
                Context.Response.End();

                return null;

            }
        }
        #endregion

        #region Login Validation windows base/ Simatic domain 
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public void LoginValidation(string token, string UserName, string Password)
        {
            ApiResponse response;

            if (token != ConfigurationManager.AppSettings["ApiToken"])
            {
                response = new ApiResponse
                {
                    Status = false,
                    MessageDescription = "Invalid Token"
                };
            }
            else
            {
                AuthService service = new AuthService();
                response = service.Login(UserName, Password);
            }

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            string Opresponse = JsonConvert.SerializeObject(response);

            Context.Response.Write(Opresponse);
            Context.Response.End();
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public void SimaticLogin()
        {
            AuthService service = new AuthService();

            var response = service.SimaticLogin();

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            string json = JsonConvert.SerializeObject(response);

            Context.Response.Write(json);
            Context.Response.End();
        }

        #endregion

        #region Time Synchronisation
        [WebMethod]
        public string TimeSync(string UG,string UN)
        {
            TimeSync obj = new TimeSync();
            return obj.SyncTime(UG, UN);
        }
        #endregion

    }
}