// Example: a payment state machine that tolerates duplicate and late notifications.
//
// Module: system-design/recipes/payment-system (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~State"
namespace Payments.Examples;

public enum PaymentState { Created, Pending, Unknown, Succeeded, Failed }

#region states
public static class PaymentStateMachine
{
    private static readonly Dictionary<PaymentState, PaymentState[]> Allowed = new()
    {
        [PaymentState.Created] = [PaymentState.Pending],
        // A timeout does not mean failure: the money may have been taken.
        [PaymentState.Pending] = [PaymentState.Unknown, PaymentState.Succeeded, PaymentState.Failed],
        [PaymentState.Unknown] = [PaymentState.Succeeded, PaymentState.Failed],
        [PaymentState.Succeeded] = [],
        [PaymentState.Failed] = [],
    };

    // Returns the new state; an impossible or repeated event changes nothing.
    public static PaymentState Apply(PaymentState current, PaymentState reported) =>
        Allowed[current].Contains(reported) ? reported : current;

    public static bool IsFinal(PaymentState state) => Allowed[state].Length == 0;
}
#endregion
