using System.Runtime.CompilerServices;
using ReflectionInCSharp;

public static class SensorAccessor
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_detections")]
    public static extern ref int Detections(MotionSensor sensor);
}
