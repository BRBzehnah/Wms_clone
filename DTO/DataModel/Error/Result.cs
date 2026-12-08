using System;
using System.Collections.Generic;
using System.Text;

namespace Wms_clone_Data.DataModel.Error
{


    public class Result<T>
    {
        public T? Value { get; }
        public Error? Error { get; }
        public bool IsSuccess => Error is null;
        public bool IsFailure => !IsSuccess;

        private Result(T value)
        {
            Value = value;
            Error = null;
        }

        private Result(Error error)
        {
            Value = default;
            Error = error ?? throw new ArgumentNullException(nameof(error));
        }

        public static Result<T> Success(T value) => new(value);
        public static Result<T> Failure(Error error) => new(error);

        // Позволяет писать `return cellDto;` прямо из метода сервиса
        public static implicit operator Result<T>(T value) => Success(value);

        // Позволяет писать `return new Error(...);` прямо из метода сервиса
        public static implicit operator Result<T>(Error error) => Failure(error);

        public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure)
        {
            if (IsSuccess)
                return onSuccess(Value!);

            return onFailure(Error!);
        }
    }

    public sealed class Result
    {
        public Error? Error { get; }
        public bool IsSuccess => Error is null;

        private Result()
        {
        }

        private Result(Error error)
        {
            Error = error;
        }

        public static Result Success() => new();
        public static Result Failure(Error error) => new(error);

        public static implicit operator Result(Error error) => Failure(error);
    }
}
