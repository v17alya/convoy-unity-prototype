namespace ConvoyPrototype.Game.Shapes
{
    // What a NeonShape draws. Serialized in prefabs: numbers are never changed or reused.
    public enum ShapeKind
    {
        PolygonOutline = 0,
        PolygonFill = 1,
        CircleOutline = 2,
        RadialDisc = 3,
    }
}
