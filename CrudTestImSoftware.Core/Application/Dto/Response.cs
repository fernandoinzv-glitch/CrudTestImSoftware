using CrudTestImSoftware.Core.Domain.Enums;
using System;
using System.Collections.Generic;


namespace CrudTestImSoftware.Core.Application.Dto
{
    public class Response<TEntity> : Response
    {
        public TEntity ResultEntity { get; set; }
    }
    public class Response
    {
        public bool IsValid { get; set; }

        public StatusCode StatusCode { get; set; }

        public string? Message { get; set; }

        public Exception? Exception { get; set; }

        public long TotalItems { get; set; }

        public Response()
        {
            SetFail(string.Empty);
        }

        public void SetWarning()
        {
            IsValid = true;
            StatusCode = StatusCode.Warning;
        }

        public void SetFail()
        {
            IsValid = false;
            StatusCode = StatusCode.Fail;
        }

        public void SetFail(string message)
        {
            IsValid = false;
            StatusCode = StatusCode.Fail;
            Message = message;
        }

        public void SetException(string exceptionMessage, Exception exception)
        {
            IsValid = false;
            StatusCode = StatusCode.Exception;
            Message = exceptionMessage;
            Exception = exception;
        }

        public void SetSuccess()
        {
            SetSuccess(string.Empty);
        }

        public void SetSuccess(string message)
        {
            IsValid = true;
            StatusCode = StatusCode.Success;
            Message = message;
        }
    }
}
