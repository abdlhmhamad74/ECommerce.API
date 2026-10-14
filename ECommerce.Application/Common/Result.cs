using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; }
        public IReadOnlyList<Errors> Errors { get; set; }
        public Result(bool isSuccess, IReadOnlyList<Errors>errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }
        public static Result ok()=> new(true,Array.Empty<Errors>());
        public static Result Fail(Errors error)=>new(false,new[] {error});
        public static Result Fail(IReadOnlyList<Errors> errors)=> new Result(false,errors);
    }
    public class Result<Tvalue> : Result
    {
        private readonly Tvalue _value;
        public Tvalue Data =>IsSuccess ? _value : throw new InvalidOperationException("failed to get data !");
        private Result(Tvalue value): base(true,Array.Empty<Errors>())
        {
            _value = value!;
        }

        public Result(Errors error): base(false,new[] {error})
        {
           _value = default!;
        }
        public Result(IReadOnlyList<Errors> errors): base(false,errors)
        {
            _value = default!;
        }
        public static Result<Tvalue> ok(Tvalue value)=> new Result<Tvalue>(value);
        public static new Result<Tvalue> Fail(Errors error)=> new Result<Tvalue>(error);
        public static new Result<Tvalue> Fail(IReadOnlyList<Errors> errors)=> new Result<Tvalue>(errors);

    }

}


