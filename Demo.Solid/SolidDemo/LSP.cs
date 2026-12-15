using System;
using System.Diagnostics.Tracing;

namespace SolidDemo;

public interface IArea
{
    int GetArea();
}
public class Geometry
{
    public static IArea GetShape(int unit1, int? unit2=null)
    {
        //bir biçimde....
        if (unit2.HasValue)
        {
            return new Rectangle{ Width=unit1, Height = unit2.Value};            
        }
        return new Square(){ EdgeLength = unit1};
    }

    // public int Sample(Rectangle rectangle)
    // {
    //     return rectangle.GetArea();
    // }
}

public class Rectangle : IArea
{
    public virtual int Width { get; set; } 
    public virtual int Height { get; set; }

    public int GetArea() => Width * Height;
}

public class Square :IArea //: Rectangle
{
    // public override int Width { get => base.Width; set {base.Width = value; base.Height = value; } }
    // public override int Height { get => base.Width; set {base.Width = value; base.Height = value; } }
    public int EdgeLength { get; set; }

    public int GetArea() => EdgeLength * EdgeLength;
}
