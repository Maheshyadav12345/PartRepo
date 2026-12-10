namespace ParkWise.BLL
{
    /// <summary>Outcome of a business operation: success flag, user-facing message and optional payload.</summary>
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int Id { get; set; }
        public object Data { get; set; }

        public static ServiceResult Ok(string message = "", object data = null, int id = 0)
        {
            return new ServiceResult { Success = true, Message = message, Data = data, Id = id };
        }

        public static ServiceResult Fail(string message)
        {
            return new ServiceResult { Success = false, Message = message };
        }
    }
}
