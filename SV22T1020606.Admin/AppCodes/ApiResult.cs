namespace SV22T1020606.Admin.AppCodes
{
    public class ApiResult
       
    {
        public ApiResult(int code, string message) 
        {
            Code = code;
            Message = message;
        }
        /// <summary>
        /// quy ước 1 là thành công 0 là không thành công
        /// </summary>
        public int Code { get; set; }
        public string Message { get; set; } = "";
    }
}
