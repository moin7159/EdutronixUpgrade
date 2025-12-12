using System.Net;

namespace DataModel.DTO.Response
{
    public class APIResponse
    {
        public bool IsSuccess { get; set; }
        public Object Result { get; set; }
        public HttpStatusCode statusCode { get; set; }
        public string Messages { get; set; }
    }
}
