// The match's car in simulated code, the package's PurrCar: the Box3D package's Car, which purr baked from the object's
// PurrCar (compiler/cli/unity_assets.c). The code's own object's is that component, handed to the method as a component
// is, and any other a reference to the entity that has it, an `Entity<Box3D.Car>` (Unity.Physics.Kept, which takes both).
// Each member is the field of the Car by the same name, `drive`'s CarDrive the package's.

using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PurrNet.Cheetah.CSharp
{
    public sealed partial class Lowerer
    {
        const string CarComponent = "Box3D.Car", CarDriveEnum = "Box3D.CarDrive";

        static bool IsCar(ITypeSymbol type) => type is INamedTypeSymbol n && n.Name == "PurrCar" && IsPurrApi(n);

        // Which wheels a car's throttle drives, the package's enum by the same name
        static bool IsCarDrive(ISymbol type) => type is INamedTypeSymbol n && n.TypeKind == TypeKind.Enum && n.Name == "CarDrive" && IsPurrApi(n);

        // The Box3D package's Car as C# sees it (dev.purrnet.cheetah.generated's), which a Spawn makes for one
        static bool IsPackageCar(ITypeSymbol type) => type is INamedTypeSymbol n && n.Name == "Car" && n.TypeKind == TypeKind.Struct && n.ContainingNamespace?.Name == "Box3D";

        // `car.throttle`, read or set where it is. Null for what isn't a car's
        string CarProperty(ExpressionSyntax m, ISymbol symbol)
        {
            if (!(symbol is IPropertySymbol) || symbol.IsStatic || !IsCar(symbol.ContainingType))
                return null;
            if (code == null)
                return RefuseAt(m, "PCS0521", "A car can't be read here. Read it inside a method, not in a property, operator or constant.");
            var receiver = ReceiverOf(m);
            if (receiver != null && BoundOf(receiver, code) is Bound bound && IsCar(bound.Type))
                return Expression(receiver) + "." + symbol.Name;
            if (BodyHeld(receiver, m, IsWritten(m), out bool refused) is string held)
                return held + "." + symbol.Name;
            return refused ? "default" : RefuseAt(m, "PCS0533", receiver == null
                ? "Use `GetComponent<PurrCar>()` in a method that runs for its entity."
                : $"Simulated code can't use `{receiver}` here. Use `GetComponent<PurrCar>()` for this entity, or a reference for another, like a `public PurrCar` field.");
        }

        // ...whose facts are the car the method is handed. True where it is one of the method's own car (a reference's is a
        // reference's: Identity.References)
        bool CarMemberFacts(Facts f, ExpressionSyntax node, ISymbol symbol, ExpressionSyntax receiver)
        {
            if (!(symbol is IPropertySymbol) || !IsCar(symbol.ContainingType) || !(BoundOf(receiver, f) is Bound bound) || !IsCar(bound.Type))
                return false;
            bound.Use = Max(bound.Use, IsWritten(node) ? Access.Write : Access.Read);
            return true;
        }
    }
}
