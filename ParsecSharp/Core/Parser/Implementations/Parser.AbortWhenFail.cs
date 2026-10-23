using System;

namespace ParsecSharp.Internal.Parsers;

internal sealed class AbortWhenFail<TToken, T>(IParser<TToken, T> parser, Func<IFailure<TToken, T>, string> message) : IParser<TToken, T>
{
    IResult<TToken, TResult> IParser<TToken, T>.Run<TState, TResult>(TState state, Func<IResult<TToken, T>, IResult<TToken, TResult>> cont)
        => parser.Run(state, result => result.CaseOf(
            failure => Result.Failure<TToken, T, TResult>(failure, message(failure)),
            cont));
}

internal sealed class AbortIfEntered<TToken, T>(IParser<TToken, T> parser, Func<IFailure<TToken, T>, string> message) : IParser<TToken, T>
{
    IResult<TToken, TResult> IParser<TToken, T>.Run<TState, TResult>(TState state, Func<IResult<TToken, T>, IResult<TToken, TResult>> cont)
        => parser.Run(state, result => result.CaseOf(
            failure => state.Position.Equals(failure.State.Position) ? cont(failure) : Result.Failure<TToken, T, TResult>(failure, message(failure)),
            cont));
}
