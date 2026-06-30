using NMolecules.DDD;

// Violates because the bounded-context metadata:
// - depends on itself
// - repeats the same target dependency with different casing
// - points to an undeclared target context
// - creates the transitive dependency cycle Billing -> Sales -> Shipping -> Billing
[assembly: BoundedContext(Id = "Billing", Name = "Billing", DependsOnContextIds = new[] { "Billing", "SharedKernel", "sharedkernel", "Sales" })]
[assembly: BoundedContext(Id = "Sales", Name = "Sales", DependsOnContextIds = new[] { "Shipping" })]
[assembly: BoundedContext(Id = "Shipping", Name = "Shipping", DependsOnContextIds = new[] { "Billing" })]

namespace Samples.Block06.AnalyzerWorkbench.BoundedContextDependencies;

public static class Marker
{
}
