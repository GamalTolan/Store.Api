using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Domain.Common;

public class Result
{
    protected Result(bool isSuccess, Error? error = null)
    {
        if (IsSuccess && error is not null)
            throw new InvalidOperationException("Success Result cannot has an error.");
        if (!IsSuccess && error is null)
            throw new InvalidOperationException("Error cannot be null");

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public  Error? Error { get;  }

    public bool IsFailure => !IsSuccess;

    public static Result Success()
        => new(true);
    public static Result Failure(Error error)
        => new(false,error);


}

public sealed class Result<TValue> : Result
{
    private Result(TValue? value , bool isSuccess, Error? error = null) :base(isSuccess, error)
    {
        Value = value;
        
    }
    public TValue? Value { get;  }

    public static Result<TValue> Success(TValue value)
      => new(value, true);

    public new static Result<TValue> Failure(Error error)
      => new(default, false ,error);
}
