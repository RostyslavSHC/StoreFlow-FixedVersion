namespace StoreFlow.Library.Shared.Exceptions
{
    /* Try to catch API Validatoin Exceptions and format them correctly
     *  - extends Exception class
     * Can be shared between projects for consistency:
     *  - Front end to display messages correctly from ApiValidationException
     *  - BackEnd to catch, format, and correctly present errors
     */
    public class ApiValidationException : Exception
    {
        public int StatusCode { get; }
        public Dictionary<string, string[]> Errors { get; }

        public ApiValidationException(string message, int statusCode = 400, Dictionary<string, string[]>? errors = null)
            : base(message)
        {
            StatusCode = statusCode;
            Errors = errors ?? new Dictionary<string, string[]>();
        }
    }
}
