namespace SecurityFootage.Domain
{
  public enum RequestResult
        {
            InvalidUser,
            InvalidAccess,
            LocationNotFound,
            Success,
            Conflict,
            FootageNotFound,
            SasGenerationFailed,
            EventNotFound,
            EventCreated,
            UnexpectedError
        }
}
