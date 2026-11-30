using SecurityFootage.Domain;

namespace SecurityFootage.Api.Models
{
    public class FootageRequestStatusResponse
    {
        public long Id {get; set;}
        public RequestResult Message {get; set;}
        public ProcessingStatus Status {get; set;}
        public string? SasUrl {get; set;}
        
    }
}